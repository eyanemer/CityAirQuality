using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using System.Text.Json;
using WeatherStationSimulator.Models;

namespace WeatherStationSimulator.Services;

public class MqttPublisher
{
    private readonly IMqttClient _client;

    public MqttPublisher(string brokerIp, int port, string clientId)
    {
        var factory = new MqttFactory();
        _client = factory.CreateMqttClient();

        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(brokerIp, port)
            .WithClientId(clientId)
            .Build();

        _client.ConnectAsync(options).GetAwaiter().GetResult();
        Console.WriteLine($"MQTT connected as {clientId}");
    }

    public async Task PublishAsync(string stationId, AirQualityData data)
    {
        var payload = JsonSerializer.Serialize(data);
        var msg = new MqttApplicationMessageBuilder()
            .WithTopic($"airquality/raw/{stationId}")
            .WithPayload(payload)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.PublishAsync(msg);
        Console.WriteLine($"{stationId} -> données envoyées: {payload}");
    }
}
