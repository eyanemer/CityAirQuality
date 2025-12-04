using AirQualityFilter.Models;

namespace AirQualityFilter.Services;

public static class InMemoryRepository
{
    private static long _id = 0;
    public static long Received { get; private set; } = 0;
    public static long Filtered { get; private set; } = 0;
    public static long Stored { get; private set; } = 0;

    public static List<AirQualityMeasurementRecord> AirQualityMeasurements { get; } = new();

    public static void IncReceived() => Received++;
    public static void IncFiltered() => Filtered++;
    public static void IncStored() => Stored++;

    public static AirQualityMeasurementRecord Store(ValidatedData v)
    {
        var rec = DataFilterService.ToRecord(v, ++_id);
        AirQualityMeasurements.Add(rec);
        IncStored();
        return rec;
    }

    public static string Stats() => $"Reçu: {Received}, filtré: {Filtered}, stocké: {Stored}";
}
