using Backend.Models;
using MekalaMitra.Api.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Goat> Goats => Set<Goat>();
    public DbSet<WeightLog> WeightLogs => Set<WeightLog>();
    public DbSet<HealthRecord> HealthRecords => Set<HealthRecord>();
    public DbSet<BreedingRecord> BreedingRecords => Set<BreedingRecord>();
    public DbSet<LedgerEntry> LedgerEntries => Set<LedgerEntry>();
    public DbSet<FarmUser> Users => Set<FarmUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<FarmUser>().HasData(
            new FarmUser { Id = 1, Username = "admin", Password = "1234", DisplayName = "You", Role = "Admin" },
            new FarmUser { Id = 2, Username = "mama", Password = "1234", DisplayName = "Mama", Role = "Partner" }
        );
    }

}
