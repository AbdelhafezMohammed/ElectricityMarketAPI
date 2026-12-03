using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Infrastructure.Seed;

public static class BidingZoneSeedData
{
    public static readonly BidingZone[] Rows =
    [
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000001"), Name = "DK1" },
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000002"), Name = "DK2" },
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000003"), Name = "DK3" },
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000004"), Name = "SE1" },
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000005"), Name = "SE2" },
        new() { Id = Guid.Parse("00000000-0000-0000-0000-000000000006"), Name = "No1" }
    ];
}
