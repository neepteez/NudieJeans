using System.Net;
using System.Net.Http.Json;
using Reparationstavlan.Api.Dtos;

namespace Reparationstavlan.Tests;

// MB-1 (andra kriteriet): många felaktiga inloggningsförsök på kort tid ger 429.
public class RateLimitTests : IClassFixture<RateLimitedApiFactory>
{
    private readonly RateLimitedApiFactory _factory;

    public RateLimitTests(RateLimitedApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task For_manga_felaktiga_inloggningsforsok_ger_429()
    {
        var client = _factory.CreateClient();
        var attempt = new LoginRequest { Email = TestAccounts.StoreGoteborg, Password = "fel-losenord" };

        for (var i = 0; i < 3; i++)
        {
            var response = await client.PostAsJsonAsync("/api/auth/login", attempt);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        var blocked = await client.PostAsJsonAsync("/api/auth/login", attempt);

        Assert.Equal(HttpStatusCode.TooManyRequests, blocked.StatusCode);
    }
}
