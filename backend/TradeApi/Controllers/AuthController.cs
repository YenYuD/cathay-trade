using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using TradeApi.Contracts;
using TradeApi.Infrastructure;
using TradeApi.Options;
using TradeApi.Services;

namespace TradeApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    public const string CookieName = "access_token";

    private readonly AuthService _auth;
    private readonly JwtOptions _jwt;
    private readonly IWebHostEnvironment _env;

    public AuthController(AuthService auth, IOptions<JwtOptions> jwt, IWebHostEnvironment env)
    {
        _auth = auth;
        _jwt = jwt.Value;
        _env = env;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var user = _auth.ValidateCredentials(request.Username, request.Password);
        if (user is null)
        {
            return ApiProblem.Create(StatusCodes.Status401Unauthorized, "INVALID_CREDENTIALS", "帳號或密碼錯誤");
        }

        var options = CookieOptions();
        options.Expires = DateTimeOffset.UtcNow.AddMinutes(_jwt.ExpiresMinutes);
        Response.Cookies.Append(CookieName, _auth.CreateToken(user), options);

        return Ok(new UserResponse(user.Username, user.DisplayName));
    }

    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete(CookieName, CookieOptions());
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var username = User.FindFirstValue("sub") ?? "";
        var displayName = User.FindFirstValue("name") ?? "";
        return Ok(new UserResponse(username, displayName));
    }

    private CookieOptions CookieOptions() => new()
    {
        HttpOnly = true,
        Secure = !_env.IsDevelopment(),
        SameSite = SameSiteMode.Strict,
        Path = "/"
    };
}
