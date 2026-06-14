using System.Text.Json.Serialization;

namespace Host.Polymarket.Clob.Contracts;

/// <summary>
/// Subscription message to send to CLOB WebSocket market channel.
/// Endpoint: wss://ws-subscriptions-clob.polymarket.com/ws/market
/// </summary>
public sealed record ClobSubscriptionMessage
{
    /// <summary>
    /// Channel type - always "market" for market channel.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>
    /// List of CLOB token IDs to subscribe to.
    /// </summary>
    [JsonPropertyName("assets_ids")]
    public required IReadOnlyList<string> AssetsIds { get; init; }

    /// <summary>
    /// Creates a market channel subscription message.
    /// </summary>
    public static ClobSubscriptionMessage ForMarket(IEnumerable<string> tokenIds) =>
        new()
        {
            Type = "market",
            AssetsIds = tokenIds.ToList()
        };
}
