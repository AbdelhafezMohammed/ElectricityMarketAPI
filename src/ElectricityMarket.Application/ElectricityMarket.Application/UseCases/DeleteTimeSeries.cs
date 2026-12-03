using ElectricityMarket.Domain.Entities;
using ElectricityMarket.Domain.Interfaces;
using ElectricityMarket.Infrastructure.Repositories;

namespace ElectricityMarket.Application.UseCases;

public interface IDeleteTimeSeries
{
    Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}

public class DeleteTimeSeries(ITimeSeriesRepository repository) : IDeleteTimeSeries
{
    public Task<bool> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
        => repository.DeleteAsync(id, cancellationToken);
}
