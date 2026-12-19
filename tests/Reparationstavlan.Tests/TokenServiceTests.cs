using System.Security.Cryptography;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Reparationstavlan.Api.Auth;
using Reparationstavlan.Domain;

namespace Reparationstavlan.Tests;

// Enhetstester: ingen databas, inget API.
public class TokenServiceTests
{
    private static TokenService CreateService() =>
        new(Options.Create(new JwtOptions
        {
            Key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)),
            Issuer = "test",
            Audience = "test",
            ExpiresHours = 1
        }));

    [Fact]
    public void Token_innehaller_anvandar_id_roll_och_station_for_personal()
    {
        var stationId = Guid.NewGuid();
        var user = new User { Id = Guid.NewGuid(), Role = Role.Store, StationId = stationId };

        var result = CreateService().CreateToken(user);

        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(result.Token);
        Assert.Equal(user.Id.ToString(), jwt.Claims.Single(c => c.Type == "sub").Value);
        Assert.Equal("Store", jwt.Claims.Single(c => c.Type == "role").Value);
        Assert.Equal(stationId.ToString(), jwt.Claims.Single(c => c.Type == "station").Value);
    }

    [Fact]
    public void Token_for_kund_saknar_station()
    {
        var user = new User { Id = Guid.NewGuid(), Role = Role.Customer, StationId = null };

        var result = CreateService().CreateToken(user);

        var jwt = new JsonWebTokenHandler().ReadJsonWebToken(result.Token);
        Assert.DoesNotContain(jwt.Claims, c => c.Type == "station");
    }
}
