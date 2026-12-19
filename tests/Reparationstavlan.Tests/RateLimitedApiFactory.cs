using Microsoft.AspNetCore.Hosting;

namespace Reparationstavlan.Tests;

/// <summary>Som ApiFactory men med en låg gräns (3 försök) för att kunna testa 429.</summary>
public class RateLimitedApiFactory : ApiFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.UseSetting("RateLimiting:AuthPermitLimit", "3");
        builder.UseSetting("RateLimiting:AuthWindowSeconds", "60");
    }
}
