using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Domain;

namespace Reparationstavlan.Infrastructure;

/// <summary>
/// Fyller databasen med PÅHITTAD testdata. Inga riktiga personer eller uppgifter.
/// Alla testkonton har samma påhittade lösenord (se TestPassword) och ska stå i README.
/// </summary>
public static class DbSeeder
{
    public const string TestPassword = "Test1234!";

    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Stations.AnyAsync()) return;

        var hasher = new PasswordHasher<User>();

        var gbg = new Station { Id = Guid.NewGuid(), Name = "Göteborg", Type = StationType.Egen, Active = true };
        var malmo = new Station { Id = Guid.NewGuid(), Name = "Partner Malmö", Type = StationType.Partner, Active = true };

        User MakeUser(string email, string name, Role role, Guid? stationId)
        {
            var u = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                Name = name,
                Role = role,
                StationId = stationId,
                Active = true
            };
            u.PasswordHash = hasher.HashPassword(u, TestPassword);
            return u;
        }

        var customer = MakeUser("kund@example.test", "Elin (påhittad)", Role.Customer, null);
        var storeGbg = MakeUser("butik.goteborg@example.test", "Butik Göteborg (påhittad)", Role.Store, gbg.Id);
        var storeMalmo = MakeUser("butik.malmo@example.test", "Partner Malmö (påhittad)", Role.Store, malmo.Id);
        var hq = MakeUser("hq@example.test", "Huvudkontoret (påhittad)", Role.HQ, null);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var now = DateTime.UtcNow;

        var job = new RepairJob
        {
            Id = Guid.NewGuid(),
            Code = "NJ-1001",
            CustomerId = customer.Id,
            StationId = gbg.Id,
            Damage = "Hål på knät",
            Status = JobStatus.UnderLagning,
            EstimatedReady = today.AddDays(7),
            Version = 1,
            CreatedAt = now.AddDays(-2)
        };
        job.StatusEvents.Add(new StatusEvent { Id = Guid.NewGuid(), Status = JobStatus.Inlamnad, At = now.AddDays(-2), UserId = storeGbg.Id });
        job.StatusEvents.Add(new StatusEvent { Id = Guid.NewGuid(), Status = JobStatus.UnderLagning, At = now.AddDays(-1), UserId = storeGbg.Id });

        db.Stations.AddRange(gbg, malmo);
        db.Users.AddRange(customer, storeGbg, storeMalmo, hq);
        db.Jobs.Add(job);
        await db.SaveChangesAsync();
    }
}
