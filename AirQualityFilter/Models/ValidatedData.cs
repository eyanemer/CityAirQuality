namespace AirQualityFilter.Models;

public class ValidatedData
{
    public string StationId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public Measurements Measurements { get; set; } = new();
}
