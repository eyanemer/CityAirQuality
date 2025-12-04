namespace PollutionAlert.Models;

public class PollutionAlertMessage
{
    public string AlertId { get; set; } = "";
    public string StationId { get; set; } = "";
    public DateTime Timestamp { get; set; }
    public string AqiLevel { get; set; } = "";
    public double Pm25Value { get; set; }
    public string Color { get; set; } = "";
    public string Recommendation { get; set; } = "";
    public bool ActionRequired { get; set; }
}
