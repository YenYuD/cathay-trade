using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using TradeApi.Contracts;

namespace TradeApi.Tests;

public class TradeApiFactory : WebApplicationFactory<Program>
{
    private readonly Dictionary<string, string?> _settings;

    public TradeApiFactory(Dictionary<string, string?>? settings = null)
    {
        _settings = settings ?? [];
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        foreach (var (key, value) in _settings)
        {
            builder.UseSetting(key, value);
        }
    }

    public async Task<HttpClient> LoginAsync(string username, string password = "Pass@1234")
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { username, password });
        response.EnsureSuccessStatusCode();
        return client;
    }

    public static async Task<string> ValidateAsync(HttpClient client, string productId, int quantity)
    {
        var response = await client.PostAsJsonAsync("/api/orders/validate", new { productId, quantity });
        var result = await response.Content.ReadFromJsonAsync<ValidateOrderResponse>();
        Assert.True(result!.Valid, string.Join(", ", result.Errors));
        return result.CheckoutId!;
    }

    public static Task<HttpResponseMessage> PlaceAsync(HttpClient client, string checkoutId) =>
        client.PostAsJsonAsync("/api/orders", new { checkoutId });

    public static async Task<int> StockOfAsync(HttpClient client, string productId)
    {
        var products = await client.GetFromJsonAsync<List<ProductResponse>>("/api/products");
        return products!.Single(p => p.Id == productId).Stock;
    }
}

public static class HttpResponseExtensions
{
    public static async Task<string?> ReadProblemCodeAsync(this HttpResponseMessage response)
    {
        using var json = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync());
        return json.RootElement.TryGetProperty("code", out var code) ? code.GetString() : null;
    }
}
