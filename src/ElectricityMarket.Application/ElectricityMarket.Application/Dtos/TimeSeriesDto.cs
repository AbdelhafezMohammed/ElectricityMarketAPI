using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Application.Dtos;

public record TimeSeriesPointDto(DateTime StartTimeUtc, DateTime EndTimeUtc, decimal Value);

public record TimeSeriesDto(
    Guid Id,
    TimeSeriesType Type,
    Guid BiddingZoneId,
    Guid? DestinationBiddingZoneId,
    string Unit,
    IReadOnlyList<TimeSeriesPointDto> Points)
{
    public static TimeSeriesDto FromEntity(TimeSeries series) => new(
        series.Id,
        series.Type,
        series.BiddingZoneId,
        series.DestinationBiddingZoneId,
        series.Unit,
        series.Points.Select(point => new TimeSeriesPointDto(point.StartTimeUtc, point.EndTimeUtc, point.Value)).ToList());
}
