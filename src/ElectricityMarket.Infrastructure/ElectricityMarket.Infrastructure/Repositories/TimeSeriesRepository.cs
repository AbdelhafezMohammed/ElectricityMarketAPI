using ElectricityMarket.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using ElectricityMarket.Domain;
using ElectricityMarket.Domain.Interfaces;
namespace ElectricityMarket.Infrastructure.Repositories;

public class TimeSeriesRepository(ElectricityContext context) : ITimeSeriesRepository
{
    public async Task<IReadOnlyList<TimeSeries>> GetAllAsync(Guid? biddingZoneId, DateTime? from, DateTime? to, CancellationToken cancellationToken = default)
    {
        return await context.TimeSeries
            .Include(series => series.BiddingZone)
            .Include(series => series.DestinationBiddingZone)
            .Include(series => series.Points.Where(point =>
                (!from.HasValue || point.EndTimeUtc > from.Value) &&
                (!to.HasValue || point.StartTimeUtc < to.Value)))
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<TimeSeries?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await Query()
            .AsNoTracking()
            .FirstOrDefaultAsync(series => series.Id == id, cancellationToken);
    }

    public async Task<TimeSeries> CreateAsync(TimeSeries timeSeries, CancellationToken cancellationToken = default)
    {
        await context.TimeSeries.AddAsync(timeSeries, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return timeSeries;
    }

    public async Task<TimeSeries?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.TimeSeries
            .Include(series => series.Points)
            .FirstOrDefaultAsync(series => series.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(TimeSeries timeSeries, IReadOnlyCollection<TimeSeriesPoint> removedPoints, CancellationToken cancellationToken = default)
    {
        context.TimeSeriesPoints.RemoveRange(removedPoints);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var existing = await context.TimeSeries
            .Include(series => series.Points)
            .FirstOrDefaultAsync(series => series.Id == id, cancellationToken);

        if (existing is null)
        {
            return false;
        }

        context.TimeSeriesPoints.RemoveRange(existing.Points);
        context.TimeSeries.Remove(existing);
        await context.SaveChangesAsync(cancellationToken);

        return true;
    }

    private IQueryable<TimeSeries> Query()
    {
        return context.TimeSeries
            .Include(series => series.BiddingZone)
            .Include(series => series.DestinationBiddingZone)
            .Include(series => series.Points);
    }
}
