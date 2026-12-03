using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricityMarket.Infrastructure.Configurations;

public class BidingZoneConfiguration : IEntityTypeConfiguration<BidingZone>
{
    public void Configure(EntityTypeBuilder<BidingZone> builder)
    {
        builder.HasKey(zone => zone.Id);
        builder.Property(zone => zone.Id).HasDefaultValueSql("NEWSEQUENTIALID()");
        builder.Property(zone => zone.Name).IsRequired();

        builder.HasData(BidingZoneSeedData.Rows);
    }
}
