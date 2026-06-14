using System.Text.Json.Serialization;

namespace Host.Polymarket.Clob.Contracts;

/// <summary>
/// Tick size change message from CLOB WebSocket market channel.
/// Emitted when the market's tick size is modified.
/// </summary>
public sealed record ClobTickSizeChangeMessage
{
    [JsonPropertyName("event_type")]
    public string EventType { get; init; } = "tick_size_change";

    [JsonPropertyName("asset_id")]
    public required string AssetId { get; init; }

    [JsonPropertyName("market")]
    public required string Market { get; init; }

    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    [JsonPropertyName("old_tick_size")]
    public required string OldTickSize { get; init; }

    [JsonPropertyName("new_tick_size")]
    public required string NewTickSize { get; init; }
}
