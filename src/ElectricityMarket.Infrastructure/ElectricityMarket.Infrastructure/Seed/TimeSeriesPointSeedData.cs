using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Infrastructure.Seed;

public static class TimeSeriesPointSeedData
{
    public static readonly TimeSeriesPoint[] Rows = Enumerable.Range(1, 15)
        .Select(index => new TimeSeriesPoint
        {
            Id = index,
            TimeSeriesId = Guid.Parse($"10000000-0000-0000-0000-{index:D12}"),
            StartTimeUtc = new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc),
            EndTimeUtc = new DateTime(2026, 12, 3, 11, 0, 0, DateTimeKind.Utc),
            Value = 100m + index * 2.5m
        }).ToArray();
}
