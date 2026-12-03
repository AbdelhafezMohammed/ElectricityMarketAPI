using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Domain.Interfaces;

namespace ElectricityMarket.Application.UseCases;

public record GetTimeSeriesResult(IReadOnlyList<TimeSeriesListDto>? TimeSeries, IReadOnlyDictionary<string, string[]> Errors);
public interface IGetTimeSeries
{
    Task<GetTimeSeriesResult> ExecuteAsync(Guid? biddingZoneId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
}
public class GetTimeSeries(ITimeSeriesRepository repository) : IGetTimeSeries
{
    public async Task<GetTimeSeriesResult> ExecuteAsync(Guid? biddingZoneId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        var errors = new Dictionary<string, string[]>();
        if (from.HasValue && from.Value.Kind != DateTimeKind.Utc)
        {
            errors[nameof(from)] = ["From must be a UTC timestamp."];
        }
        if (to.HasValue && to.Value.Kind != DateTimeKind.Utc)
        {
            errors[nameof(to)] = ["To must be a UTC timestamp."];
        }
        if (from.HasValue && to.HasValue && from.Value >= to.Value)
        {
            errors[nameof(to)] = ["To must be later than from."];
        }
        if (errors.Count > 0)
        {
            return new(null, errors);
        }
        var series = await repository.GetAllAsync(biddingZoneId, from, to, cancellationToken);
        return new(series.Select(TimeSeriesListDto.FromEntity).ToList(), errors);
    }
}
