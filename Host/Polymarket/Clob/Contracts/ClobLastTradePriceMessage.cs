namespace Host.Polymarket.Clob.Contracts;

using System.Text.Json.Serialization;

public sealed record ClobLastTradePriceMessage
{
    [JsonPropertyName("asset_id")]
    public string AssetId { get; init; } = null!;

    [JsonPropertyName("event_type")]
    public string EventType { get; init; } = null!;

    [JsonPropertyName("fee_rate_bps")]
    public string FeeRateBps { get; init; } = null!;

    [JsonPropertyName("market")]
    public string Market { get; init; } = null!;

    [JsonPropertyName("price")]
    public string Price { get; init; }

    [JsonPropertyName("side")]
    public string Side { get; init; } = null!;

    [JsonPropertyName("size")]
    public string Size { get; init; } = null!;

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; init; } = null!;
}
