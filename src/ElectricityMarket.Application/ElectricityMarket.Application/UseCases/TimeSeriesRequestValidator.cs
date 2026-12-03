using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Domain.Entities;

namespace ElectricityMarket.Application.UseCases;

internal static class TimeSeriesRequestValidator
{
    public static (TimeSeries? Entity, Dictionary<string, string[]> Errors) Validate(CreateTimeSeriesDto request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var errors = new Dictionary<string, string[]>();
        if (!request.Type.HasValue || !Enum.IsDefined(request.Type.Value))
        {
            errors[nameof(request.Type)] = ["A valid time series type is required."];
        }
        if (request.BiddingZoneId == Guid.Empty)
        {
            errors[nameof(request.BiddingZoneId)] = ["A bidding zone ID is required."];
        }
        if (string.IsNullOrWhiteSpace(request.Unit))
        {
            errors[nameof(request.Unit)] = ["A unit is required."];
        }
        if (request.Points is null || request.Points.Count == 0)
        {
            errors[nameof(request.Points)] = ["At least one point is required."];
        }
  
        if (errors.Count > 0)
        {
            return (null, errors);
        }
        var entity = new TimeSeries
        {
            Type = request.Type!.Value,
            BiddingZoneId = request.BiddingZoneId,
            DestinationBiddingZoneId = request.DestinationBiddingZoneId,
            Unit = request.Unit!,
            Points = request.Points!.Select(point => new TimeSeriesPoint
            {
                StartTimeUtc = point!.StartTimeUtc!.Value,
                EndTimeUtc = point.EndTimeUtc!.Value,
                Value = point.Value!.Value
            }).ToList()
        };
        if (entity.HasOverlappingPoints())
        {
            errors[nameof(request.Points)] = ["Point intervals must not overlap."];
            return (null, errors);
        }
        return (entity, errors);
    }
}
