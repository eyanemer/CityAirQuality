using MQTTnet;
using MQTTnet.Client;
using System.Text.Json;
using PollutionAlert.Models;

namespace PollutionAlert.Services;

public class MqttConsumerAlert
{
    private readonly IMqttClient _client;
    private readonly WebSocketNotifier _ws;

    public MqttConsumerAlert(string brokerIp, int port, WebSocketNotifier ws)
    {
        _ws = ws;

        var factory = new MqttFactory();
        _client = factory.CreateMqttClient();

        var options = new MQTTnet.Client.MqttClientOptionsBuilder()
            .WithTcpServer(brokerIp, port)
            .WithClientId("pollution_alert_service")
            .Build();

        _client.ConnectAsync(options).Wait();
        _client.ApplicationMessageReceivedAsync += OnMessageReceived;

        // Surveille uniquement la station nord
        _client.SubscribeAsync("airquality/clean/station_nord").Wait();

        Console.WriteLine("PollutionAlert: abonné à airquality/clean/station_nord");
    }

    private async Task OnMessageReceived(MqttApplicationMessageReceivedEventArgs e)
    {
        var json = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
        var clean = JsonSerializer.Deserialize<ValidatedData>(json);
        if (clean == null) return;

        var level = AlertService.CalculateAqiLevel(clean.Measurements.Pm25, out string color);

        // Notifie seulement si MAUVAIS ou TRES MAUVAIS
        if (level == "MAUVAIS" || level == "TRES MAUVAIS")
        {
            var alert = AlertService.BuildAlert(clean.StationId, clean.Measurements.Pm25, level, color);
            var alertJson = JsonSerializer.Serialize(alert);
            await _ws.BroadcastAsync(alertJson);
            Console.WriteLine($" Notification envoyée [{alert.StationId}] AQI={level} PM2.5={alert.Pm25Value}");
        }
        else
        {
            Console.WriteLine($" AQI={level} [{clean.StationId}] -> pas de notification");
        }
    }
}
