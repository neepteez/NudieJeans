using System.Security.Cryptography;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Reparationstavlan.Tests;

/// <summary>
/// Startar hela API:et i minnet med en egen tillfällig SQLite-databas och en slumpad JWT-nyckel.
/// Ingen hemlighet ligger i koden. Spärren mot för många inloggningsförsök är hög här
/// så att vanliga tester inte stoppas av den (se RateLimitedApiFactory).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _dbFile = Path.Combine(Path.GetTempPath(), $"test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Default", $"Data Source={_dbFile};Pooling=False");
        builder.UseSetting("Seed:Enabled", "true");
        builder.UseSetting("Jwt:Key", Convert.ToBase64String(RandomNumberGenerator.GetBytes(48)));
        builder.UseSetting("RateLimiting:AuthPermitLimit", "1000");
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        try { File.Delete(_dbFile); } catch { /* spelar ingen roll om filen är låst */ }
    }
}
