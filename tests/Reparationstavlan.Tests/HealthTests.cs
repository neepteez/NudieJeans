using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Reparationstavlan.Tests;

// Rökprov: visar att appen startar i testmiljö och att CI kan köra tester.
// Senare byter vi till en egen factory med en egen testdatabas för varje test.
public class HealthTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HealthTests(WebApplicationFactory<Program> factory)
    {
        var dbFile = Path.Combine(Path.GetTempPath(), $"test-{Guid.NewGuid():N}.db");
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseSetting("ConnectionStrings:Default", $"Data Source={dbFile}");
            builder.UseSetting("Seed:Enabled", "true");
        });
    }

    [Fact]
    public async Task Health_returns_200()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
