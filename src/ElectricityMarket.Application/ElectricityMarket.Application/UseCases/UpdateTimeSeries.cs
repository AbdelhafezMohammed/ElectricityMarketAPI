using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Domain.Interfaces;

namespace ElectricityMarket.Application.UseCases;

public record UpdateTimeSeriesResult(TimeSeriesDto? TimeSeries, IReadOnlyDictionary<string, string[]> Errors);
public interface IUpdateTimeSeries
{
    Task<UpdateTimeSeriesResult> ExecuteAsync(Guid id, UpdateTimeSeriesDto request, CancellationToken cancellationToken = default);
}
public class UpdateTimeSeries(ITimeSeriesRepository repository) : IUpdateTimeSeries
{
    public async Task<UpdateTimeSeriesResult> ExecuteAsync(Guid id, UpdateTimeSeriesDto request, CancellationToken cancellationToken = default)
    {
        var (entity, errors) = TimeSeriesRequestValidator.Validate(request);
        if (entity is null)
        {
            return new(null, errors);
        }
        var existing = await repository.GetForUpdateAsync(id, cancellationToken);
        if (existing is null)
        {
            return new(null, errors);
        }

        existing.Type = entity.Type;
        existing.BiddingZoneId = entity.BiddingZoneId;
        existing.DestinationBiddingZoneId = entity.DestinationBiddingZoneId;
        existing.Unit = entity.Unit;

        var pointsByStartTime = existing.Points.ToDictionary(point => point.StartTimeUtc);
        var updatedStartTimes = entity.Points.Select(point => point.StartTimeUtc).ToHashSet();
        var removedPoints = existing.Points.Where(point => !updatedStartTimes.Contains(point.StartTimeUtc)).ToList();
        foreach (var point in removedPoints)
        {
            existing.Points.Remove(point);
        }

        foreach (var point in entity.Points)
        {
            if (pointsByStartTime.TryGetValue(point.StartTimeUtc, out var existingPoint))
            {
                existingPoint.EndTimeUtc = point.EndTimeUtc;
                existingPoint.Value = point.Value;
            }
            else
            {
                existing.Points.Add(point);
            }
        }

        await repository.UpdateAsync(existing, removedPoints, cancellationToken);
        return new(TimeSeriesDto.FromEntity(existing), errors);
    }
}
