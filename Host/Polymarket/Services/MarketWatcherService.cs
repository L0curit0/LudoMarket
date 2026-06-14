using System.Globalization;
using System.Text.Json;
using Host.Polymarket.Alerts;
using Host.Polymarket.Clob;
using Host.Polymarket.Clob.Contracts;
using Host.Polymarket.Gamma;
using Host.Polymarket.Gamma.Contracts;
using Host.Telegram;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace Host.Polymarket.Services;

/// <summary>
/// Background service that watches Polymarket markets for price changes.
/// Fetches markets via Gamma API, subscribes to CLOB WebSocket, and triggers alerts.
/// </summary>
public sealed class MarketWatcherService : BackgroundService
{
    private readonly ILogger<MarketWatcherService> _logger;
    private readonly IGammaApi _gammaApi;
    private readonly ClobWebSocketClient _webSocketClient;
    private readonly MarketStateStore _stateStore;
    private readonly ITelegramNotificationService _telegramService;
    private readonly IMemoryCache _eventCooldownCache;
    private readonly PolymarketSettings _polymarketSettings;
    private readonly AlertSettings _alertSettings;
    private const int PageSize = 300;

    public MarketWatcherService(
        ILogger<MarketWatcherService> logger,
        IGammaApi gammaApi,
        ClobWebSocketClient webSocketClient,
        MarketStateStore stateStore,
        ITelegramNotificationService telegramService,
        IMemoryCache eventCooldownCache,
        IOptions<PolymarketSettings> polymarketSettings,
        IOptions<AlertSettings> alertSettings)
    {
        _logger = logger;
        _gammaApi = gammaApi;
        _webSocketClient = webSocketClient;
        _stateStore = stateStore;
        _telegramService = telegramService;
        _eventCooldownCache = eventCooldownCache;
        _polymarketSettings = polymarketSettings.Value;
        _alertSettings = alertSettings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("MarketWatcherService starting");

        try
        {
            // 1. Fetch markets for all configured category slugs
            await FetchAndPopulateMarketsAsync(stoppingToken);

            // 2. Start WebSocket connection with reconnection loop
            await RunWebSocketLoopAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("MarketWatcherService stopping");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "MarketWatcherService encountered an error");
            throw;
        }
    }

    private async Task FetchAndPopulateMarketsAsync(CancellationToken ct)
    {
        _logger.LogInformation("Fetching markets for categories: {Categories}",
            string.Join(", ", _polymarketSettings.Categories.Select(c => c.Slug)));

        foreach (var categoryFilter in _polymarketSettings.Categories)
        {
            try
            {
                _logger.LogInformation("Fetching events for category: {Category}", categoryFilter.Slug);

                var totalEventCount = 0;
                var offset = 0;

                while (true)
                {
                    var events = await _gammaApi.GetEventsAsync(
                        tagSlug: categoryFilter.Slug,
                        active: true,
                        closed: false,
                        limit: PageSize,
                        offset: offset,
                        ct: ct);

                    foreach (var evt in events.Where(x =>
                        x.Tags.Any(y => string.Equals(y.Slug, categoryFilter.Slug, StringComparison.OrdinalIgnoreCase)) &&
                        !x.Tags.Any(y => categoryFilter.ExcludeSlugs.Contains(y.Slug))))
                    {
                        PopulateMarketsFromEvent(evt);
                    }

                    totalEventCount += events.Count;

                    if (events.Count < PageSize)
                        break;

                    offset += PageSize;
                }

                _logger.LogInformation("Fetched {EventCount} events for category {Category}",
                    totalEventCount, categoryFilter.Slug);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch events for category: {Category}", categoryFilter.Slug);
            }
        }

        _logger.LogInformation("Tracking {OutcomeCount} outcomes across {MarketCount} markets",
            _stateStore.OutcomeCount, _stateStore.MarketCount);

        // Send startup notification to Telegram
        var startupMessage = $"""
            🚀 *Started tracking prices!*
            
            📊 *Categories:* {string.Join(", ", _polymarketSettings.Categories.Select(c => c.Slug))}
            🏪 *Markets tracked:* {_stateStore.MarketCount}
            ⏰ *Started at:* {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm:ss} UTC
            """;
        await _telegramService.SendMessageAsync(startupMessage, ct);
    }

    private void PopulateMarketsFromEvent(GammaEvent evt)
    {
        foreach (var market in evt.Markets)
        {
            if (string.IsNullOrEmpty(market.ClobTokenIds))
                continue;

            // Parse CLOB token IDs from JSON string array
            var tokenIds = ParseJsonStringArray(market.ClobTokenIds);
            var outcomes = ParseJsonStringArray(market.Outcomes ?? "[]");

            if (tokenIds.Count == 0)
                continue;

            // Add market info (keyed by MarketId)
            _stateStore.AddMarket(market.Id, new MarketInfo
            {
                EventId = evt.Id,
                EventSlug = evt.Slug,
                MarketQuestion = market.Question,
                Outcomes = outcomes
            });

            // Add outcome states (keyed by AssetId)
            for (var i = 0; i < tokenIds.Count; i++)
            {
                var tokenId = tokenIds[i];
                var relatedAssetIds = tokenIds.Where(id => id != tokenId).ToHashSet();

                _stateStore.AddOutcome(tokenId, new OutcomeState
                {
                    MarketId = market.Id,
                    OutcomeIndex = i,
                    RelatedAssetIds = relatedAssetIds
                });
            }
        }
    }

    private static List<string> ParseJsonStringArray(string? json)
    {
        if (string.IsNullOrEmpty(json))
            return [];

        try
        {
            return JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch
        {
            return [];
        }
    }

    private async Task RunWebSocketLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                // Connect to WebSocket
                await _webSocketClient.ConnectAsync(ct);

                // Subscribe to all tracked assets
                var assetIds = _stateStore.GetAllAssetIds().ToList();
                if (assetIds.Count > 0)
                {
                    await _webSocketClient.SubscribeAsync(assetIds, ct);
                }

                // Process messages until disconnected
                await ProcessMessagesAsync(ct);
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "WebSocket error, reconnecting in {Delay}",
                    _polymarketSettings.ReconnectDelay);
            }

            if (!ct.IsCancellationRequested)
            {
                await Task.Delay(_polymarketSettings.ReconnectDelay, ct);
            }
        }
    }

    private async Task ProcessMessagesAsync(CancellationToken ct)
    {
        // Reader is cancelled when the connection drops so it does not outlive this
        // connection. The channel is SingleReader, so a leaked reader would clash
        // with the one started on the next reconnect.
        using var readCts = CancellationTokenSource.CreateLinkedTokenSource(ct);

        var readTask = Task.Run(async () =>
        {
            try
            {
                await foreach (var trade in _webSocketClient.LastTradePrices.ReadAllAsync(readCts.Token))
                {
                    await ProcessLastTradePriceAsync(trade);
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the connection is lost and the reader is cancelled.
            }
        }, readCts.Token);

        // Wait for either the read task to complete OR the connection to be lost
        await Task.WhenAny(readTask, _webSocketClient.ConnectionLost);

        // Stop and observe the reader before returning so the next reconnect starts clean.
        await readCts.CancelAsync();
        await readTask;

        _logger.LogInformation("ProcessMessagesAsync ended, connection lost: {IsLost}", !_webSocketClient.IsConnected);
    }

    private async Task ProcessLastTradePriceAsync(ClobLastTradePriceMessage trade)
    {
        var outcome = _stateStore.GetOutcome(trade.AssetId);
        if (outcome is null)
            return;

        if (!decimal.TryParse(trade.Price, NumberStyles.Any, CultureInfo.InvariantCulture, out var price))
        {
            _logger.LogWarning("Cannot parse price for {AssetId}: {Price}", trade.AssetId, trade.Price);
            return;
        }

        var size = decimal.TryParse(trade.Size, NumberStyles.Any, CultureInfo.InvariantCulture, out var s) ? s : 0m;
        var windows = _alertSettings.Thresholds.Select(t => t.Window).ToList();
        var timestamp = DateTimeOffset.UtcNow;

        outcome.PriceTracker.UpdatePrice(price, timestamp, windows);

        await CheckThresholdsAsync(outcome, price, size);
    }

    private async Task CheckThresholdsAsync(OutcomeState outcome, decimal currentPrice, decimal size)
    {
        foreach (var threshold in _alertSettings.Thresholds)
        {
            var percentageChange = outcome.PriceTracker.CalculatePercentageChange(currentPrice, threshold.Window);

            if (percentageChange.HasValue && percentageChange.Value >= threshold.PercentageChange)
            {
                var market = _stateStore.GetMarket(outcome.MarketId);

                if (market is null)
                {
                    _logger.LogWarning("Market not found for MarketId: {MarketId}", outcome.MarketId);
                    return;
                }

                // Check if this event is in cooldown
                var cooldownKey = $"event_cooldown:{market.EventId}";
                if (_eventCooldownCache.TryGetValue(cooldownKey, out _))
                {
                    _logger.LogDebug("Event {EventId} is in cooldown, skipping alert", market.EventId);
                    return;
                }

                var outcomeName = market.GetOutcomeName(outcome.OutcomeIndex);
                var referenceData = outcome.PriceTracker.GetReferenceData(threshold.Window);

                if (referenceData is null)
                {
                    _logger.LogWarning("Reference data not found for threshold window: {Window}", threshold.Window);
                    return;
                }

                var (originalPrice, capturedAt) = referenceData.Value;
                var elapsed = DateTimeOffset.UtcNow - capturedAt;
                var priceDirection = currentPrice >= originalPrice ? "📈" : "📉";

                _logger.LogWarning(
                    "ALERT: {Market} [{Outcome}] changed {Change:F2}% in {Elapsed} (threshold: {Threshold}%), Size: {Size:F2}",
                    market.MarketQuestion,
                    outcomeName,
                    percentageChange.Value,
                    FormatTimeSpan(elapsed),
                    threshold.PercentageChange,
                    size);

                // Reset all related outcomes to avoid duplicate Yes/No alerts
                _stateStore.ResetRelatedOutcomes(outcome);
                outcome.PriceTracker.Reset();

                // Send Telegram notification
                var message = FormatAlertMessage(
                    market,
                    outcomeName,
                    priceDirection,
                    percentageChange.Value,
                    originalPrice,
                    currentPrice,
                    elapsed,
                    size);

                await _telegramService.SendMessageAsync(message);

                // Add event to cooldown cache
                _eventCooldownCache.Set(cooldownKey, true, _alertSettings.EventCooldown);

                // Only trigger one alert at a time (we reset, so exit)
                return;
            }
        }
    }

    private static string FormatAlertMessage(
        MarketInfo market,
        string outcomeName,
        string priceDirection,
        decimal percentageChange,
        decimal originalPrice,
        decimal currentPrice,
        TimeSpan elapsed,
        decimal size)
    {
        return $"""
            {priceDirection} *Price Alert*
            
            *Market:* {market.MarketQuestion}
            *Outcome:* {outcomeName}
            *Change:* {priceDirection} {percentageChange:F2}% in {FormatTimeSpan(elapsed)}
            *Price:* {originalPrice:P0} → {currentPrice:P0}
            *Size:* {size:F2}
            
            [View on Polymarket]({market.PolymarketUrl})
            """;
    }

    private static string FormatTimeSpan(TimeSpan timeSpan)
    {
        var parts = new List<string>();

        if (timeSpan.Hours > 0)
            parts.Add($"{timeSpan.Hours} hour{(timeSpan.Hours > 1 ? "s" : "")}");

        if (timeSpan.Minutes > 0)
            parts.Add($"{timeSpan.Minutes} minute{(timeSpan.Minutes > 1 ? "s" : "")}");

        if (timeSpan.Seconds > 0 || parts.Count == 0)
            parts.Add($"{timeSpan.Seconds} second{(timeSpan.Seconds != 1 ? "s" : "")}");

        return string.Join(" ", parts);
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("MarketWatcherService stopping");
        await _webSocketClient.DisconnectAsync();
        await base.StopAsync(cancellationToken);
    }
}