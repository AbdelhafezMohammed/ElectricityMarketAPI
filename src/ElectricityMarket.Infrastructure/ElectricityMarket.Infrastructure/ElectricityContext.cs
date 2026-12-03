using ElectricityMarket.Infrastructure.Configurations;
using ElectricityMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ElectricityMarket.Infrastructure;

public class ElectricityContext(DbContextOptions<ElectricityContext> options) : DbContext(options)
{
    public DbSet<BidingZone> BidingZones => Set<BidingZone>();
    public DbSet<TimeSeries> TimeSeries => Set<TimeSeries>();
    public DbSet<TimeSeriesPoint> TimeSeriesPoints => Set<TimeSeriesPoint>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BidingZoneConfiguration).Assembly);
    }
}
