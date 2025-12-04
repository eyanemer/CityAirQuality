using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace CityAlertApp.Services;

public class WebSocketClient
{
    private readonly ClientWebSocket _ws = new();
    private readonly List<string> _last5 = new();

    public async Task ConnectAsync(string url = "ws://localhost:5002/alerts")
    {
        await _ws.ConnectAsync(new Uri(url), CancellationToken.None);
        Console.WriteLine($"🟢 CityAlertApp connecté à {url}");
        _ = Task.Run(ReceiveLoop);
    }

    private async Task ReceiveLoop()
    {
        var buffer = new byte[4096];

        while (_ws.State == WebSocketState.Open)
        {
            var result = await _ws.ReceiveAsync(buffer, CancellationToken.None);
            if (result.MessageType == WebSocketMessageType.Close) break;

            var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
            DisplayAlert(json);
        }
    }

    private void DisplayAlert(string json)
    {
        try
        {
            var doc = JsonDocument.Parse(json);
            var level = doc.RootElement.GetProperty("AqiLevel").GetString();
            var color = doc.RootElement.GetProperty("Color").GetString();
            var station = doc.RootElement.GetProperty("StationId").GetString();
            var pm25 = doc.RootElement.GetProperty("Pm25Value").GetDouble();
            var ts = doc.RootElement.GetProperty("Timestamp").GetDateTime();
            var rec = doc.RootElement.GetProperty("Recommendation").GetString();

            Console.ForegroundColor = color switch
            {
                "green" => ConsoleColor.Green,
                "yellow" => ConsoleColor.Yellow,
                "orange" => ConsoleColor.DarkYellow,
                "red" => ConsoleColor.Red,
                _ => ConsoleColor.White
            };

            string line = $"🛑 [{ts:HH:mm:ss}] 📍 {station} | AQI={level} | PM2.5={pm25} µg/m³ | 📢 {rec}";
            Console.WriteLine(line);
            Console.ResetColor();

            _last5.Add(line);
            if (_last5.Count > 5) _last5.RemoveAt(0);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n Historique des 5 dernières alertes :");
            foreach (var l in _last5) Console.WriteLine(" - " + l);
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"⚠️ Erreur lors de l'affichage de l'alerte : {ex.Message}");
            Console.ResetColor();
        }
    }
}
