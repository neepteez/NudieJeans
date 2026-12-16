using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default")
                      ?? "Data Source=reparationstavlan.db"));

var app = builder.Build();

// Skapa/uppdatera databasen vid start och fyll med påhittad testdata om det är påslaget.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
    if (app.Configuration.GetValue<bool>("Seed:Enabled"))
    {
        await DbSeeder.SeedAsync(db);
    }
}

app.MapControllers();
app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.Run();

// Behövs för att integrationstester (WebApplicationFactory) ska hitta appen.
public partial class Program { }
