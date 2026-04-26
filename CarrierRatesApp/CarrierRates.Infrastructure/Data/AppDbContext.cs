using CarrierRates.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CarrierRates.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<CarrierConfig> Carriers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Seed some data
        modelBuilder.Entity<CarrierConfig>().HasData(
            new CarrierConfig { Id = 1, Name = "FedEx", ApiUrl = "https://api.fedex.com/rates", IsActive = true },
            new CarrierConfig { Id = 2, Name = "DHL", ApiUrl = "https://api.dhl.com/rates", IsActive = true },
            new CarrierConfig { Id = 3, Name = "UPS", ApiUrl = "https://api.ups.com/rates", IsActive = true }
        );
    }
}
