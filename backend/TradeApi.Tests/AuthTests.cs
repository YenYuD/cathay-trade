using System.Net;
using System.Net.Http.Json;
using TradeApi.Contracts;

namespace TradeApi.Tests;

public class AuthTests : IDisposable
{
    private readonly TradeApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Login_with_wrong_password_returns_401_with_code()
    {
        var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login", new { username = "demo", password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("INVALID_CREDENTIALS", await response.ReadProblemCodeAsync());
    }

    [Fact]
    public async Task Login_sets_http_only_strict_cookie()
    {
        var client = _factory.CreateClient(new() { HandleCookies = false });

        var response = await client.PostAsJsonAsync("/api/auth/login", new { username = "demo", password = "Demo@1234" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"));
        Assert.StartsWith("access_token=", cookie);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Me_returns_logged_in_user()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var user = await client.GetFromJsonAsync<UserResponse>("/api/auth/me");

        Assert.Equal(new UserResponse("demo", "示範使用者"), user);
    }

    [Fact]
    public async Task Me_after_logout_returns_401()
    {
        var client = await _factory.LoginAsync("demo", "Demo@1234");

        var logout = await client.PostAsync("/api/auth/logout", null);
        var me = await client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Products_require_login()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("UNAUTHORIZED", await response.ReadProblemCodeAsync());
    }
}
