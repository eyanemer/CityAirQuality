using WeatherStationSimulator.Models;
using WeatherStationSimulator.Services;

string brokerIp = "192.168.232.128";
int brokerPort = 1883;

var publisher = new MqttPublisher(brokerIp, brokerPort, "simulator_dual");
var rand = new Random();

// Mode test pour forcer des alertes fréquentes
bool testMode = true;

AirQualityData GenData(string stationId)
{
    double pm25 = testMode
        ? Math.Round(40 + rand.NextDouble() * 50, 1)  // 40-90 µg/m3 -> MAUVAIS/TRES MAUVAIS
        : Math.Round(8 + rand.NextDouble() * 80, 1);  // 8-88 µg/m3

    return new AirQualityData
    {
        StationId = stationId,
        Timestamp = DateTime.UtcNow,
        Measurements = new Measurements
        {
            Pm25 = pm25,
            Pm10 = Math.Round(15 + rand.NextDouble() * 150, 1),
            O3 = Math.Round(20 + rand.NextDouble() * 80, 1),
            Co2 = Math.Round(380 + rand.NextDouble() * 200, 1),
            Temperature = Math.Round(5 + rand.NextDouble() * 35, 1),
            Humidity = Math.Round(20 + rand.NextDouble() * 70, 1)
        }
    };
}

while (true)
{
    var nord = GenData("station_nord");
    var sud = GenData("station_sud");

    await publisher.PublishAsync("station_nord", nord);
    await publisher.PublishAsync("station_sud", sud);

    await Task.Delay(TimeSpan.FromSeconds(5));
}
