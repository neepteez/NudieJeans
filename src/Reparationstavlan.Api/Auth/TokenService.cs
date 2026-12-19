using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Reparationstavlan.Domain;

namespace Reparationstavlan.Api.Auth;

public record TokenResult(string Token, DateTime ExpiresAt);

public interface ITokenService
{
    TokenResult CreateToken(User user);
}

public class TokenService : ITokenService
{
    private readonly JwtOptions _options;

    public TokenService(IOptions<JwtOptions> options)
    {
        _options = options.Value;
    }

    public TokenResult CreateToken(User user)
    {
        // Id och station tas ALLTID från token på serversidan, aldrig från anropet.
        var claims = new List<Claim>
        {
            new Claim("sub", user.Id.ToString()),
            new Claim("role", user.Role.ToString())
        };
        if (user.StationId is Guid stationId)
        {
            claims.Add(new Claim("station", stationId.ToString()));
        }

        var expires = DateTime.UtcNow.AddHours(_options.ExpiresHours);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));

        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _options.Issuer,
            Audience = _options.Audience,
            Expires = expires,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        var token = new JsonWebTokenHandler().CreateToken(descriptor);
        return new TokenResult(token, expires);
    }
}
