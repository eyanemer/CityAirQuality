using PollutionAlert.Models;

namespace PollutionAlert.Services;

public static class AlertService
{
    public static string CalculateAqiLevel(double pm25, out string color)
    {
        if (pm25 <= 12) { color = "green"; return "BON"; }
        if (pm25 <= 32) { color = "yellow"; return "MOYEN"; }
        if (pm25 <= 55) { color = "orange"; return "MAUVAIS"; }
        color = "red"; return "TRES MAUVAIS";
    }

    public static PollutionAlertMessage BuildAlert(string stationId, double pm25, string level, string color)
    {
        return new PollutionAlertMessage
        {
            AlertId = Guid.NewGuid().ToString("N"),
            StationId = stationId,
            Timestamp = DateTime.UtcNow,
            AqiLevel = level,
            Pm25Value = pm25,
            Color = color,
            Recommendation = level switch
            {
                "MAUVAIS" => "Évitez les activités sportives en extérieur",
                "TRES MAUVAIS" => "Restez à l’intérieur, fermez les fenêtres",
                _ => "Aucune"
            },
            ActionRequired = level == "TRES MAUVAIS"
        };
    }
}
