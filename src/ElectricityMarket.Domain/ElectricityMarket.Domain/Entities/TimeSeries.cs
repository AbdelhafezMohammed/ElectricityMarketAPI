namespace ElectricityMarket.Domain.Entities;

public class TimeSeries
{
    public Guid Id { get; set; }
    public TimeSeriesType Type { get; set; }
    public Guid BiddingZoneId { get; set; }
    public BidingZone BiddingZone { get; set; } = null!;
    public Guid? DestinationBiddingZoneId { get; set; }
    public BidingZone? DestinationBiddingZone { get; set; }
    public string Unit { get; set; } = string.Empty;
    public ICollection<TimeSeriesPoint> Points { get; set; } = new List<TimeSeriesPoint>();

    public bool HasOverlappingPoints()
    {
        var points = Points.OrderBy(point => point.StartTimeUtc).ToList();
        for (var i = 1; i < points.Count; i++)
        {
            if (points[i].StartTimeUtc < points[i - 1].EndTimeUtc)
            {
                return true;
            }
        }
        return false;
    }
}

public enum TimeSeriesType
{
    Production,
    Consumption,
}
