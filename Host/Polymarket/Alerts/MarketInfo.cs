namespace Host.Polymarket.Alerts;

/// <summary>
/// Read-only market metadata for alert messages, keyed by MarketId in the store.
/// </summary>
public class MarketInfo
{
    /// <summary>
    /// Event ID from Gamma API - used for cooldown tracking.
    /// </summary>
    public required string EventId { get; init; }

    /// <summary>
    /// Event slug for building Polymarket URL.
    /// </summary>
    public required string EventSlug { get; init; }

    /// <summary>
    /// Market question/title for display in alerts.
    /// </summary>
    public required string MarketQuestion { get; init; }

    /// <summary>
    /// Outcome names (e.g., ["Yes", "No"]).
    /// </summary>
    public required IReadOnlyList<string> Outcomes { get; init; }

    /// <summary>
    /// Gets the Polymarket URL for this market.
    /// </summary>
    public string PolymarketUrl => $"https://polymarket.com/event/{EventSlug}";

    /// <summary>
    /// Gets the outcome name by index.
    /// </summary>
    public string GetOutcomeName(int index) =>
        index < Outcomes.Count ? Outcomes[index] : $"Outcome {index}";
}
