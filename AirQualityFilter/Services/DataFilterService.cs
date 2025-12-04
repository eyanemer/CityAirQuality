using AirQualityFilter.Models;

namespace AirQualityFilter.Services;

public static class DataFilterService
{
    public static bool IsValid(AirQualityData d, out string reason)
    {
        reason = "";
        var m = d.Measurements;

        if (d.Timestamp > DateTime.UtcNow) { reason = "timestamp futur"; return false; }
        if (m.Pm25 < 0 || m.Pm25 > 500) { reason = "PM2.5 hors plage"; return false; }
        if (m.Pm10 < 0 || m.Pm10 > 600) { reason = "PM10 hors plage"; return false; }
        if (m.Temperature < -20 || m.Temperature > 50) { reason = "Température hors plage"; return false; }
        if (m.Humidity < 0 || m.Humidity > 100) { reason = "Humidité hors plage"; return false; }

        return true;
    }

    public static ValidatedData ToValidated(AirQualityData d) => new()
    {
        StationId = d.StationId,
        Timestamp = d.Timestamp,
        Measurements = d.Measurements
    };

    public static AirQualityMeasurementRecord ToRecord(ValidatedData v, long id) => new()
    {
        Id = id,
        StationId = v.StationId,
        Timestamp = v.Timestamp,
        Pm25 = v.Measurements.Pm25,
        Pm10 = v.Measurements.Pm10,
        Temperature = v.Measurements.Temperature,
        Humidity = v.Measurements.Humidity
    };
}
