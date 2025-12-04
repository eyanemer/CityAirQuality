using PollutionAlert.Services;

var ws = new WebSocketNotifier("http://localhost:5002/");
ws.Start();

var consumer = new MqttConsumerAlert("192.168.232.128", 1883, ws);
Console.WriteLine(" PollutionAlert démarré (WebSocket ws://localhost:5002/alerts)");
await Task.Delay(Timeout.Infinite);
