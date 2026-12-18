using System.Net;
using System.Net.Http.Json;
using TradeApi.Contracts;
using static TradeApi.Tests.TradeApiFactory;

namespace TradeApi.Tests;

public class ConcurrencyTests : IDisposable
{
    private readonly TradeApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Hundred_concurrent_orders_for_five_vip_seats_create_exactly_five()
    {
        var checkouts = new List<(HttpClient Client, string CheckoutId)>();
        for (var user = 1; user <= 10; user++)
        {
            var client = await _factory.LoginAsync($"user{user:D2}");
            for (var i = 0; i < 10; i++)
            {
                checkouts.Add((client, await ValidateAsync(client, "vip", 1)));
            }
        }

        var responses = await Task.WhenAll(checkouts.Select(c => PlaceAsync(c.Client, c.CheckoutId)));

        Assert.Equal(5, responses.Count(r => r.StatusCode == HttpStatusCode.Created));
        Assert.Equal(95, responses.Count(r => r.StatusCode == HttpStatusCode.Conflict));
        Assert.Equal(0, await StockOfAsync(checkouts[0].Client, "vip"));
    }

    [Fact]
    public async Task Same_checkout_submitted_concurrently_creates_one_order()
    {
        var client = await _factory.LoginAsync("user01");
        var checkoutId = await ValidateAsync(client, "general", 2);

        var responses = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => PlaceAsync(client, checkoutId)));
        var orders = await Task.WhenAll(responses.Select(r => r.Content.ReadFromJsonAsync<OrderResponse>()));

        Assert.Single(responses, r => r.StatusCode == HttpStatusCode.Created);
        Assert.Single(orders.Select(o => o!.OrderId).Distinct());
        Assert.Equal(198, await StockOfAsync(client, "general"));
    }

    [Fact]
    public async Task Too_many_order_requests_return_429_with_code()
    {
        var client = await _factory.LoginAsync("user01");

        var responses = await Task.WhenAll(Enumerable.Range(0, 40).Select(_ =>
            client.PostAsJsonAsync("/api/orders/validate", new { productId = "online", quantity = 1 })));

        var limited = responses.Where(r => r.StatusCode == HttpStatusCode.TooManyRequests).ToList();
        Assert.Equal(10, limited.Count);
        Assert.Equal("TOO_MANY_REQUESTS", await limited[0].ReadProblemCodeAsync());
    }
}
