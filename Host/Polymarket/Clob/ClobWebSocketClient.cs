using System.Net.NetworkInformation;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using Host.Polymarket.Clob.Contracts;
using Microsoft.Extensions.Options;

namespace Host.Polymarket.Clob;

/// <summary>
/// WebSocket client for Polymarket CLOB market channel.
/// Uses Channel for backpressure-aware message dispatch.
/// </summary>
public sealed class ClobWebSocketClient : IAsyncDisposable
{
    private readonly ILogger<ClobWebSocketClient> _logger;
    private readonly PolymarketSettings _settings;
    private readonly Channel<ClobLastTradePriceMessage> _lastTradePriceChannel;

    private static readonly TimeSpan PingInterval = TimeSpan.FromSeconds(30);
    private readonly byte[] PingMessage = "PING"u8.ToArray();
    private const string PongMessage = "PONG";

    private ClientWebSocket? _webSocket;
    private CancellationTokenSource? _connectionCts;
    private TaskCompletionSource? _connectionLostTcs;
    private Task? _receiveTask;
    private Task? _pingTask;
    private bool _disposed;

    public ClobWebSocketClient(
        ILogger<ClobWebSocketClient> logger,
        IOptions<PolymarketSettings> settings)
    {
        _logger = logger;
        _settings = settings.Value;

        // Bounded channel for backpressure
        var options = new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = true
        };

        _lastTradePriceChannel = Channel.CreateBounded<ClobLastTradePriceMessage>(options);
    }

    /// <summary>
    /// Channel for last trade price messages (emitted when trades execute).
    /// </summary>
    public ChannelReader<ClobLastTradePriceMessage> LastTradePrices => _lastTradePriceChannel.Reader;

    /// <summary>
    /// Indicates if the WebSocket is currently connected.
    /// </summary>
    public bool IsConnected => _webSocket?.State == WebSocketState.Open;

    /// <summary>
    /// Task that completes when the connection is lost. Await this to detect disconnection.
    /// </summary>
    public Task ConnectionLost => _connectionLostTcs?.Task ?? Task.CompletedTask;

    /// <summary>
    /// Connects to the WebSocket server.
    /// </summary>
    public async Task ConnectAsync(CancellationToken ct)
    {
        if (_webSocket?.State == WebSocketState.Open)
            return;

        await DisconnectAsync();

        _webSocket = new ClientWebSocket();

        _logger.LogInformation("Connecting to CLOB WebSocket at {Url}", _settings.ClobWebSocketUrl);

        await _webSocket.ConnectAsync(new Uri(_settings.ClobWebSocketUrl), ct);

        _logger.LogInformation("Connected to CLOB WebSocket");

        // Create connection lost signal
        _connectionLostTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        // Start receiving messages and ping loop
        _connectionCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        _receiveTask = ReceiveLoopAsync(_connectionCts.Token);
        _pingTask = PingLoopAsync(_connectionCts.Token);
    }

    /// <summary>
    /// Subscribes to market updates for the given asset IDs.
    /// </summary>
    public async Task SubscribeAsync(List<string> assetIds, CancellationToken ct)
    {
        if (_webSocket?.State != WebSocketState.Open)
            throw new InvalidOperationException("WebSocket is not connected");

        if (assetIds.Count == 0)
        {
            _logger.LogWarning("No asset IDs to subscribe to");
            return;
        }

        var subscription = ClobSubscriptionMessage.ForMarket(assetIds);
        var json = JsonSerializer.Serialize(subscription, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        });

        _logger.LogInformation("Subscribing to {Count} assets", assetIds.Count);

        var bytes = Encoding.UTF8.GetBytes(json);
        await _webSocket.SendAsync(bytes, WebSocketMessageType.Text, true, ct);
    }

    /// <summary>
    /// Disconnects from the WebSocket.
    /// </summary>
    public async Task DisconnectAsync()
    {
        if (_connectionCts is not null)
        {
            await _connectionCts.CancelAsync();
            _connectionCts.Dispose();
            _connectionCts = null;
        }

        // Wait for tasks to complete
        if (_receiveTask is not null)
        {
            try
            {
                await _receiveTask;
            }
            catch (OperationCanceledException)
            {
                // Expected
            }
            _receiveTask = null;
        }

        if (_pingTask is not null)
        {
            try
            {
                await _pingTask;
            }
            catch (OperationCanceledException)
            {
                // Expected
            }
            _pingTask = null;
        }

        if (_webSocket is not null)
        {
            if (_webSocket.State == WebSocketState.Open)
            {
                try
                {
                    await _webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Error closing WebSocket");
                }
            }

            _webSocket.Dispose();
            _webSocket = null;
        }
    }

    /// <summary>
    /// Sends PING messages at regular intervals to keep the connection alive.
    /// </summary>
    private async Task PingLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _webSocket?.State == WebSocketState.Open)
        {
            try
            {
                await Task.Delay(PingInterval, ct);

                if (_webSocket?.State == WebSocketState.Open)
                {
                    await _webSocket.SendAsync(PingMessage, WebSocketMessageType.Text, true, ct);
                    _logger.LogDebug("Sent PING to WebSocket");
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (WebSocketException ex)
            {
                _logger.LogWarning(ex, "WebSocket error during ping");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error sending ping");
            }
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken ct)
    {
        var buffer = new byte[8192];
        var messageBuffer = new List<byte>();

        while (!ct.IsCancellationRequested && _webSocket?.State == WebSocketState.Open)
        {
            try
            {
                var result = await _webSocket.ReceiveAsync(buffer, ct);

                if (result.MessageType == WebSocketMessageType.Close)
                {
                    _logger.LogInformation("WebSocket closed by server");
                    break;
                }

                messageBuffer.AddRange(buffer.AsSpan(0, result.Count).ToArray());

                if (result.EndOfMessage)
                {
                    var json = Encoding.UTF8.GetString(messageBuffer.ToArray());
                    messageBuffer.Clear();

                    if (string.Equals(PongMessage, json, StringComparison.OrdinalIgnoreCase))
                        continue;

                    await ProcessMessageAsync(json);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (WebSocketException ex)
            {
                _logger.LogError(ex, "WebSocket error, will attempt reconnect");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving WebSocket message");
            }
        }

        // Signal that connection is lost
        _connectionLostTcs?.TrySetResult();
        _logger.LogInformation("WebSocket receive loop ended");
    }

    private async Task ProcessMessageAsync(string json)
    {
        try
        {
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            if (!root.TryGetProperty("event_type", out var eventTypeProp))
            {
                _logger.LogDebug("Received message without event_type: {Json}", json);
                return;
            }

            var eventType = eventTypeProp.GetString();
            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };

            switch (eventType)
            {
                case "last_trade_price":
                    var lastTradePrice = JsonSerializer.Deserialize<ClobLastTradePriceMessage>(json, options);
                    if (lastTradePrice is not null)
                        await _lastTradePriceChannel.Writer.WriteAsync(lastTradePrice);
                    break;

                default:
                    _logger.LogDebug("Ignoring event type: {EventType}", eventType);
                    break;
            }
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Failed to parse WebSocket message: {Json}", json);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;

        await DisconnectAsync();

        _lastTradePriceChannel.Writer.Complete();
    }
}
