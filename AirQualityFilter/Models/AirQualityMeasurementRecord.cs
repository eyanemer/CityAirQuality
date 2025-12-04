namespace AirQualityFilter.Models;

public class AirQualityMeasurementRecord
{
    public long Id { get; set; }
    public string StationId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public double Pm25 { get; set; }
    public double Pm10 { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}
