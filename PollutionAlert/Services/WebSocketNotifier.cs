using System.Net;
using System.Net.WebSockets;
using System.Text;

namespace PollutionAlert.Services;

public class WebSocketNotifier
{
    private readonly List<WebSocket> _clients = new();
    private readonly HttpListener _listener = new();

    public string UrlPrefix { get; }

    public WebSocketNotifier(string urlPrefix = "http://localhost:5002/")
    {
        UrlPrefix = urlPrefix;
        _listener.Prefixes.Add(urlPrefix);
    }

    public void Start()
    {
        _listener.Start();
        Console.WriteLine($"WebSocket serveur sur {UrlPrefix}alerts");

        Task.Run(async () =>
        {
            while (true)
            {
                var ctx = await _listener.GetContextAsync();
                if (ctx.Request.IsWebSocketRequest && ctx.Request.Url.AbsolutePath == "/alerts")
                {
                    var wsCtx = await ctx.AcceptWebSocketAsync(null);
                    var ws = wsCtx.WebSocket;
                    _clients.Add(ws);
                    Console.WriteLine("Client WebSocket connecté.");

                    _ = Task.Run(async () =>
                    {
                        var buffer = new byte[1024];
                        try
                        {
                            while (ws.State == WebSocketState.Open)
                            {
                                var res = await ws.ReceiveAsync(buffer, CancellationToken.None);
                                if (res.MessageType == WebSocketMessageType.Close) break;
                            }
                        }
                        catch { }
                        finally
                        {
                            _clients.Remove(ws);
                            try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None); } catch { }
                        }
                    });
                }
                else
                {
                    ctx.Response.StatusCode = 400;
                    ctx.Response.Close();
                }
            }
        });
    }

    public async Task BroadcastAsync(string message)
    {
        byte[] buffer = Encoding.UTF8.GetBytes(message);
        var dead = new List<WebSocket>();

        foreach (var ws in _clients.ToList())
        {
            if (ws.State == WebSocketState.Open)
            {
                try
                {
                    await ws.SendAsync(new ArraySegment<byte>(buffer), WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch { dead.Add(ws); }
            }
            else
            {
                dead.Add(ws);
            }
        }

        foreach (var d in dead)
        {
            _clients.Remove(d);
            try { await d.CloseAsync(WebSocketCloseStatus.NormalClosure, "closing", CancellationToken.None); } catch { }
        }
    }
}
