using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricityMarket.Infrastructure.Configurations;

public class TimeSeriesPointConfiguration : IEntityTypeConfiguration<TimeSeriesPoint>
{
    public void Configure(EntityTypeBuilder<TimeSeriesPoint> builder)
    {
        builder.HasKey(point => point.Id);
        builder.Property(point => point.Value).HasPrecision(18, 6);
        builder.HasData(TimeSeriesPointSeedData.Rows);
    }
}
