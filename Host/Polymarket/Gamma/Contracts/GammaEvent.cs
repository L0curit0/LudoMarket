using System.Text.Json.Serialization;

namespace Host.Polymarket.Gamma.Contracts;

/// <summary>
/// Event from Polymarket Gamma API containing one or more markets.
/// </summary>
public sealed record GammaEvent
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("ticker")]
    public string? Ticker { get; init; }

    [JsonPropertyName("slug")]
    public required string Slug { get; init; }

    [JsonPropertyName("title")]
    public required string Title { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("resolutionSource")]
    public string? ResolutionSource { get; init; }

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    [JsonPropertyName("active")]
    public bool Active { get; init; }

    [JsonPropertyName("closed")]
    public bool Closed { get; init; }

    [JsonPropertyName("archived")]
    public bool Archived { get; init; }

    [JsonPropertyName("new")]
    public bool New { get; init; }

    [JsonPropertyName("featured")]
    public bool Featured { get; init; }

    [JsonPropertyName("restricted")]
    public bool Restricted { get; init; }

    [JsonPropertyName("enableOrderBook")]
    public bool EnableOrderBook { get; init; }

    [JsonPropertyName("negRisk")]
    public bool NegRisk { get; init; }

    [JsonPropertyName("volume")]
    public decimal Volume { get; init; }

    [JsonPropertyName("liquidity")]
    public decimal Liquidity { get; init; }

    [JsonPropertyName("volume24hr")]
    public decimal Volume24hr { get; init; }

    [JsonPropertyName("volume1wk")]
    public decimal Volume1wk { get; init; }

    [JsonPropertyName("volume1mo")]
    public decimal Volume1mo { get; init; }

    [JsonPropertyName("volume1yr")]
    public decimal Volume1yr { get; init; }

    [JsonPropertyName("openInterest")]
    public decimal OpenInterest { get; init; }

    [JsonPropertyName("competitive")]
    public decimal Competitive { get; init; }

    [JsonPropertyName("commentCount")]
    public int CommentCount { get; init; }

    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("creationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonPropertyName("image")]
    public string? Image { get; init; }

    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    [JsonPropertyName("markets")]
    public IReadOnlyList<GammaMarket> Markets { get; init; } = [];

    [JsonPropertyName("tags")]
    public IReadOnlyList<GammaTag> Tags { get; init; } = [];
}
