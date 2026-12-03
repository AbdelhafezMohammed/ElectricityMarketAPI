namespace ElectricityMarket.Domain.Entities;

public class TimeSeriesPoint
{
    public int Id { get; set; }
    public Guid TimeSeriesId { get; set; }
    public DateTime StartTimeUtc { get; set; }
    public DateTime EndTimeUtc { get; set; }
    public decimal Value { get; set; }
}
