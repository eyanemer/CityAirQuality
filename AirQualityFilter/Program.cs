using AirQualityFilter.Services;

Console.WriteLine(" AirQualityFilter démarré...");
var consumer = new MqttConsumerFilter("192.168.232.128", 1883);
await Task.Delay(Timeout.Infinite);
