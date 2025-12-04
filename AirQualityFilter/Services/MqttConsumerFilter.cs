using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;
using System.Text.Json;
using AirQualityFilter.Models;

namespace AirQualityFilter.Services;

public class MqttConsumerFilter
{
    private readonly IMqttClient _client;

    public MqttConsumerFilter(string brokerIp, int port)
    {
        var factory = new MqttFactory();
        _client = factory.CreateMqttClient();

        _client.ApplicationMessageReceivedAsync += OnMessageReceived;

        Task.Run(async () =>
        {
            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(brokerIp, port)
                .WithClientId("airquality_filter")
                .Build();

            await _client.ConnectAsync(options);
            await _client.SubscribeAsync("airquality/raw/+");

            Console.WriteLine("AirQualityFilter: abonné à airquality/raw/+");
        });
    }

    private async Task OnMessageReceived(MqttApplicationMessageReceivedEventArgs e)
    {
        InMemoryRepository.IncReceived();

        var json = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
        var raw = JsonSerializer.Deserialize<AirQualityData>(json);
        if (raw == null) return;

        if (!DataFilterService.IsValid(raw, out string reason))
        {
            InMemoryRepository.IncFiltered();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⛔ Rejeté [{raw.StationId}] ({reason}) | {InMemoryRepository.Stats()}");
            Console.ResetColor();
            return;
        }

        var validated = DataFilterService.ToValidated(raw);
        var rec = InMemoryRepository.Store(validated);

        var payloadOut = JsonSerializer.Serialize(validated);
        var msgOut = new MqttApplicationMessageBuilder()
            .WithTopic($"airquality/clean/{validated.StationId}")
            .WithPayload(payloadOut)
            .WithQualityOfServiceLevel(MqttQualityOfServiceLevel.AtLeastOnce)
            .Build();

        await _client.PublishAsync(msgOut);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"✅ Stocké id={rec.Id} [{rec.StationId}] pm25={rec.Pm25} pm10={rec.Pm10} temp={rec.Temperature} hum={rec.Humidity} | {InMemoryRepository.Stats()}");
        Console.ResetColor();
    }
}
