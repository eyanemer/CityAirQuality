namespace WeatherStationSimulator.Models;

public class AirQualityData
{
    public string StationId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public Measurements Measurements { get; set; } = new();
}

public class Measurements
{
    public double Pm25 { get; set; }
    public double Pm10 { get; set; }
    public double O3 { get; set; }
    public double Co2 { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}
