using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using TradeApi.Options;

namespace TradeApi.Services;

public class AuthService
{
    private readonly List<UserAccount> _users;
    private readonly JwtOptions _jwt;

    public AuthService(IOptions<List<UserAccount>> users, IOptions<JwtOptions> jwt)
    {
        _users = users.Value;
        _jwt = jwt.Value;
    }

    public UserAccount? ValidateCredentials(string username, string password)
    {
        var user = _users.FirstOrDefault(u => u.Username == username);
        if (user is null)
        {
            return null;
        }

        var expected = Encoding.UTF8.GetBytes(user.Password);
        var actual = Encoding.UTF8.GetBytes(password);
        return CryptographicOperations.FixedTimeEquals(expected, actual) ? user : null;
    }

    public string CreateToken(UserAccount user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims:
            [
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim("name", user.DisplayName)
            ],
            expires: DateTime.UtcNow.AddMinutes(_jwt.ExpiresMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
