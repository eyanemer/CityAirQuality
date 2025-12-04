using CityAlertApp.Services;

Console.WriteLine(" CityAlertApp démarrage...");
var client = new WebSocketClient();
await client.ConnectAsync("ws://localhost:5002/alerts");
await Task.Delay(Timeout.Infinite);
