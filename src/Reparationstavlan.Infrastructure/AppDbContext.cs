using Microsoft.EntityFrameworkCore;
using Reparationstavlan.Domain;

namespace Reparationstavlan.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Station> Stations => Set<Station>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RepairJob> Jobs => Set<RepairJob>();
    public DbSet<StatusEvent> StatusEvents => Set<StatusEvent>();
    public DbSet<JobComment> Comments => Set<JobComment>();
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<DiscountCode> DiscountCodes => Set<DiscountCode>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Station>(e =>
        {
            e.Property(x => x.Type).HasConversion<string>();
        });

        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>();
            e.HasOne(x => x.Station).WithMany(s => s.Staff)
                .HasForeignKey(x => x.StationId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<RepairJob>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Version).IsConcurrencyToken();
            e.HasOne(x => x.Customer).WithMany(u => u.Jobs)
                .HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Station).WithMany(s => s.Jobs)
                .HasForeignKey(x => x.StationId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<StatusEvent>(e =>
        {
            e.Property(x => x.Status).HasConversion<string>();
            e.HasOne(x => x.Job).WithMany(j => j.StatusEvents)
                .HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<JobComment>(e =>
        {
            e.HasOne(x => x.Job).WithMany(j => j.Comments)
                .HasForeignKey(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User).WithMany()
                .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        });

        b.Entity<Offer>(e =>
        {
            e.Property(x => x.Answer).HasConversion<string>();
            e.HasOne(x => x.Job).WithOne(j => j.Offer)
                .HasForeignKey<Offer>(x => x.JobId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<DiscountCode>(e =>
        {
            e.HasIndex(x => x.Code).IsUnique();
            e.HasOne(x => x.Offer).WithOne(o => o.DiscountCode)
                .HasForeignKey<DiscountCode>(x => x.OfferId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
