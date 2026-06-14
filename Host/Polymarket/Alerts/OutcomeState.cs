namespace Host.Polymarket.Alerts;

/// <summary>
/// Lightweight tracker for each outcome, keyed by AssetId in the store.
/// </summary>
public class OutcomeState
{
    /// <summary>
    /// Market ID from Gamma API - used to look up MarketInfo for alerts.
    /// </summary>
    public required string MarketId { get; init; }

    /// <summary>
    /// Index of this outcome in the market's outcomes array.
    /// </summary>
    public required int OutcomeIndex { get; init; }

    /// <summary>
    /// Asset IDs of other outcomes in the same market.
    /// Used to reset related price trackers to prevent duplicate alerts.
    /// </summary>
    public required HashSet<string> RelatedAssetIds { get; init; }

    /// <summary>
    /// Price tracker for this outcome.
    /// </summary>
    public PriceTracker PriceTracker { get; } = new();
}
