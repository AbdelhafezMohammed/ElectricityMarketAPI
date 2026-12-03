using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Application.Dtos;
using ElectricityMarket.Infrastructure.Repositories;
using ElectricityMarket.Domain.Interfaces;

namespace ElectricityMarket.Application.UseCases;

public interface IGetTimeSeriesById
{
    Task<TimeSeriesDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class GetTimeSeriesById(ITimeSeriesRepository repository) : IGetTimeSeriesById
{
    public async Task<TimeSeriesDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await repository.GetByIdAsync(id, cancellationToken);
        return result is null ? null : TimeSeriesDto.FromEntity(result);
    }
}
