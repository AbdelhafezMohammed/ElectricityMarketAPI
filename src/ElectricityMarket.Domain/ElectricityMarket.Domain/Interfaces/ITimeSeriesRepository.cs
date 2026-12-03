using ElectricityMarket.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricityMarket.Domain.Interfaces
{
    public interface ITimeSeriesRepository
    {
        Task<IReadOnlyList<TimeSeries>> GetAllAsync(Guid? biddingZoneId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default);
        Task<TimeSeries?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<TimeSeries> CreateAsync(TimeSeries timeSeries, CancellationToken cancellationToken = default);
        Task<TimeSeries?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
        Task UpdateAsync(TimeSeries timeSeries, IReadOnlyCollection<TimeSeriesPoint> removedPoints, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
