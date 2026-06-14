using System.Collections.Concurrent;

namespace Host.Polymarket.Alerts;

/// <summary>
/// Thread-safe store for outcome states and market info.
/// </summary>
public class MarketStateStore
{
    private readonly ConcurrentDictionary<string, OutcomeState> _outcomes = new();
    private readonly ConcurrentDictionary<string, MarketInfo> _markets = new();

    /// <summary>
    /// Gets an outcome state by asset ID.
    /// </summary>
    public OutcomeState? GetOutcome(string assetId) =>
        _outcomes.TryGetValue(assetId, out var outcome) ? outcome : null;

    /// <summary>
    /// Gets market info by market ID.
    /// </summary>
    public MarketInfo? GetMarket(string marketId) =>
        _markets.TryGetValue(marketId, out var market) ? market : null;

    /// <summary>
    /// Adds or updates an outcome state.
    /// </summary>
    public void AddOutcome(string assetId, OutcomeState outcome) =>
        _outcomes.TryAdd(assetId, outcome);

    /// <summary>
    /// Adds or updates market info.
    /// </summary>
    public void AddMarket(string marketId, MarketInfo market) =>
        _markets.TryAdd(marketId, market);

    /// <summary>
    /// Resets price trackers for all related outcomes (including the current one).
    /// Call after triggering an alert to prevent duplicate Yes/No alerts.
    /// </summary>
    public void ResetRelatedOutcomes(OutcomeState outcome)
    {
        outcome.PriceTracker.Reset();

        foreach (var relatedAssetId in outcome.RelatedAssetIds)
        {
            if (_outcomes.TryGetValue(relatedAssetId, out var related))
            {
                related.PriceTracker.Reset();
            }
        }
    }

    /// <summary>
    /// Gets all tracked asset IDs.
    /// </summary>
    public IEnumerable<string> GetAllAssetIds() => _outcomes.Keys;

    /// <summary>
    /// Number of outcomes being tracked.
    /// </summary>
    public int OutcomeCount => _outcomes.Count;

    /// <summary>
    /// Number of markets being tracked.
    /// </summary>
    public int MarketCount => _markets.Count;
}
