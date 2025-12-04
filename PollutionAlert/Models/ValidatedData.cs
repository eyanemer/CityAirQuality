namespace PollutionAlert.Models;

public class ValidatedData
{
    public string StationId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public Measurements Measurements { get; set; } = new();
}

public class Measurements
{
    public double Pm25 { get; set; }
    public double Pm10 { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
}
