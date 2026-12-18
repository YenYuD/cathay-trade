using System.Net;
using System.Net.Http.Json;
using TradeApi.Contracts;
using static TradeApi.Tests.TradeApiFactory;

namespace TradeApi.Tests;

public class PlaceOrderTests : IDisposable
{
    private readonly TradeApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Placing_order_returns_201_and_decrements_stock()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");
        var checkoutId = await ValidateAsync(client, "general", 2);

        var response = await PlaceAsync(client, checkoutId);
        var order = await response.Content.ReadFromJsonAsync<OrderResponse>();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Matches(@"^ORD\d{14}$", order!.OrderId);
        Assert.Equal(1200, order.Total);
        Assert.Equal(198, await StockOfAsync(client, "general"));
    }

    [Fact]
    public async Task Resubmitting_same_checkout_returns_same_order_without_charging_stock_again()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");
        var checkoutId = await ValidateAsync(client, "general", 2);

        var first = await (await PlaceAsync(client, checkoutId)).Content.ReadFromJsonAsync<OrderResponse>();
        var again = await PlaceAsync(client, checkoutId);
        var second = await again.Content.ReadFromJsonAsync<OrderResponse>();

        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(first!.OrderId, second!.OrderId);
        Assert.Equal(198, await StockOfAsync(client, "general"));
    }

    [Fact]
    public async Task Another_users_checkout_returns_404()
    {
        var owner = await _factory.LoginAsync("demo", "Demo@1234");
        var other = await _factory.LoginAsync("user01");
        var checkoutId = await ValidateAsync(owner, "general", 1);

        var response = await PlaceAsync(other, checkoutId);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("CHECKOUT_NOT_FOUND", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Unknown_checkout_returns_404()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var response = await PlaceAsync(client, "not-a-checkout");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("CHECKOUT_NOT_FOUND", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Expired_checkout_returns_410()
    {
        using var factory = new TradeApiFactory(new() { ["Checkout:TtlSeconds"] = "1" });
        var client = await factory.LoginAsync("demo", "Demo@1234");
        var checkoutId = await ValidateAsync(client, "general", 1);

        await Task.Delay(TimeSpan.FromSeconds(1.5));
        var response = await PlaceAsync(client, checkoutId);

        Assert.Equal((HttpStatusCode)410, response.StatusCode);
        Assert.Equal("CHECKOUT_EXPIRED", await response.ReadProblemCodeAsync());
        Assert.Equal(200, await StockOfAsync(client, "general"));
    }

    [Fact]
    public async Task Stock_taken_after_validation_returns_409()
    {
        var first = await _factory.LoginAsync("user01");
        var second = await _factory.LoginAsync("user02");
        var lateCheckout = await ValidateAsync(second, "vip", 1);
        for (var i = 0; i < 5; i++)
        {
            var response = await PlaceAsync(first, await ValidateAsync(first, "vip", 1));
            response.EnsureSuccessStatusCode();
        }

        var late = await PlaceAsync(second, lateCheckout);

        Assert.Equal(HttpStatusCode.Conflict, late.StatusCode);
        Assert.Equal("INSUFFICIENT_STOCK", await late.ReadProblemCodeAsync());
    }
}
