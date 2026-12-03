using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Application.Dtos;

public class CreateTimeSeriesDto
{
    public TimeSeriesType? Type { get; init; }
    public Guid BiddingZoneId { get; init; }
    public Guid? DestinationBiddingZoneId { get; init; }
    public string? Unit { get; init; }
    public IReadOnlyList<CreateTimeSeriesPointDto?>? Points { get; init; }
}

public sealed class UpdateTimeSeriesDto : CreateTimeSeriesDto;

public sealed class CreateTimeSeriesPointDto
{
    public DateTime? StartTimeUtc { get; init; }
    public DateTime? EndTimeUtc { get; init; }
    public decimal? Value { get; init; }
}
