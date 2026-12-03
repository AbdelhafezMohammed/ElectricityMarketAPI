using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricityMarket.Infrastructure.Configurations;

public class TimeSeriesConfiguration : IEntityTypeConfiguration<TimeSeries>
{
    public void Configure(EntityTypeBuilder<TimeSeries> builder)
    {
        builder.HasKey(series => series.Id);
        builder.Property(series => series.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(series => series.Unit).IsRequired();

        builder.HasOne(series => series.BiddingZone)
            .WithMany()
            .HasForeignKey(series => series.BiddingZoneId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(series => series.DestinationBiddingZone)
            .WithMany()
            .HasForeignKey(series => series.DestinationBiddingZoneId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasMany(series => series.Points)
            .WithOne()
            .HasForeignKey(point => point.TimeSeriesId)
            .IsRequired()
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasData(TimeSeriesSeedData.Rows);
    }
}
