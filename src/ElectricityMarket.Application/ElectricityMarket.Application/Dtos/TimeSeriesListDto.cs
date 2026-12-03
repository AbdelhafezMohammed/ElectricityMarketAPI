using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Application.Dtos;

public record TimeSeriesListDto(
    Guid Id,
    string Type,
    string BiddingZone,
    string? DestinationBiddingZone,
    string Unit,
    IReadOnlyList<TimeSeriesPointDto> Points)
{
    public static TimeSeriesListDto FromEntity(TimeSeries series) => new(
        series.Id,
        series.Type.ToString(),
        series.BiddingZone.Name,
        series.DestinationBiddingZone?.Name,
        series.Unit,
        series.Points.Select(point => new TimeSeriesPointDto(point.StartTimeUtc, point.EndTimeUtc, point.Value)).ToList());
}
