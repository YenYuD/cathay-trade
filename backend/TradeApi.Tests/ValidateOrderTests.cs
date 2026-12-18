using System.Net;
using System.Net.Http.Json;
using System.Text;
using TradeApi.Contracts;

namespace TradeApi.Tests;

public class ValidateOrderTests : IDisposable
{
    private readonly TradeApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Products_list_has_four_tickets_with_five_vip_seats()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var products = await client.GetFromJsonAsync<List<ProductResponse>>("/api/products");

        Assert.Equal(4, products!.Count);
        Assert.Equal(5, products.Single(p => p.Id == "vip").Stock);
    }

    [Fact]
    public async Task Valid_order_returns_summary_and_checkout()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var response = await client.PostAsJsonAsync("/api/orders/validate", new { productId = "general", quantity = 2 });
        var result = await response.Content.ReadFromJsonAsync<ValidateOrderResponse>();

        Assert.True(result!.Valid);
        Assert.Empty(result.Errors);
        Assert.Equal(1200, result.Summary!.Total);
        Assert.False(string.IsNullOrEmpty(result.CheckoutId));
        Assert.True(result.ExpiresAt > DateTimeOffset.UtcNow);
    }

    [Theory]
    [InlineData("vip", 2, "每筆最多購買 1 張")]
    [InlineData("vip", 0, "購買數量至少為 1")]
    [InlineData("vip", -3, "購買數量至少為 1")]
    [InlineData("online", 999, "剩餘名額不足，目前剩 500 張")]
    [InlineData("unknown", 1, "查無此商品")]
    public async Task Invalid_order_returns_200_with_error_and_no_checkout(string productId, int quantity, string expectedError)
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var response = await client.PostAsJsonAsync("/api/orders/validate", new { productId, quantity });
        var result = await response.Content.ReadFromJsonAsync<ValidateOrderResponse>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(result!.Valid);
        Assert.Contains(expectedError, result.Errors);
        Assert.Null(result.CheckoutId);
    }

    [Theory]
    [InlineData("\"abc\"")]
    [InlineData("1.5")]
    public async Task Malformed_quantity_returns_400_with_code(string quantity)
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");
        var body = new StringContent($$"""{"productId":"vip","quantity":{{quantity}}}""", Encoding.UTF8, "application/json");

        var response = await client.PostAsync("/api/orders/validate", body);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("INVALID_REQUEST", await response.ReadProblemCodeAsync());
    }
}
