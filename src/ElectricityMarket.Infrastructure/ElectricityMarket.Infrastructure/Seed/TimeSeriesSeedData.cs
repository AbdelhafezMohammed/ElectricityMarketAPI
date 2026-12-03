using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Infrastructure.Seed;

public static class TimeSeriesSeedData
{
    public static readonly TimeSeries[] Rows =
    [
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000005"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000003"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000002"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000006"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000004"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000002"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000004"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000005"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000003"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000002"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000006"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000003"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000005"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000007"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000004"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000008"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000004"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000003"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000009"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000005"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000006"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000010"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000005"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000002"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000011"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000006"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000004"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000012"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000006"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), Unit = "MW" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000013"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000006"), Unit = "MWh" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000014"), Type = TimeSeriesType.Consumption, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000003"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000001"), Unit = "MWh" },
        new() { Id = Guid.Parse("10000000-0000-0000-0000-000000000015"), Type = TimeSeriesType.Production, BiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000005"), DestinationBiddingZoneId = Guid.Parse("00000000-0000-0000-0000-000000000004"), Unit = "MWh" }
    ];
}
