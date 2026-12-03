using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Domain.Interfaces;

namespace ElectricityMarket.Application.UseCases;

public record CreateTimeSeriesResult(TimeSeriesDto? TimeSeries, IReadOnlyDictionary<string, string[]> Errors);
public interface ICreateTimeSeries
{
    Task<CreateTimeSeriesResult> ExecuteAsync(CreateTimeSeriesDto request, CancellationToken cancellationToken = default);
}
public class CreateTimeSeries(ITimeSeriesRepository repository) : ICreateTimeSeries
{
    public async Task<CreateTimeSeriesResult> ExecuteAsync(CreateTimeSeriesDto request, CancellationToken cancellationToken = default)
    {
        var (entity, errors) = TimeSeriesRequestValidator.Validate(request);
        if (entity is null)
        {
            return new(null, errors);
        }
        var created = await repository.CreateAsync(entity, cancellationToken);
        return new(TimeSeriesDto.FromEntity(created), errors);
    }
}
