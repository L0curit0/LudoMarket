using System.Text.Json.Serialization;

namespace Host.Polymarket.Gamma.Contracts;

/// <summary>
/// Market within an event from Polymarket Gamma API.
/// </summary>
public sealed record GammaMarket
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("question")]
    public required string Question { get; init; }

    [JsonPropertyName("conditionId")]
    public required string ConditionId { get; init; }

    [JsonPropertyName("slug")]
    public required string Slug { get; init; }

    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonPropertyName("resolutionSource")]
    public string? ResolutionSource { get; init; }

    [JsonPropertyName("category")]
    public string? Category { get; init; }

    /// <summary>
    /// JSON string array like ["Yes", "No"]
    /// </summary>
    [JsonPropertyName("outcomes")]
    public string? Outcomes { get; init; }

    /// <summary>
    /// JSON string array of decimal prices like ["0.55", "0.45"]
    /// </summary>
    [JsonPropertyName("outcomePrices")]
    public string? OutcomePrices { get; init; }

    /// <summary>
    /// JSON string array of CLOB token IDs for WebSocket subscription.
    /// </summary>
    [JsonPropertyName("clobTokenIds")]
    public string? ClobTokenIds { get; init; }

    [JsonPropertyName("active")]
    public bool Active { get; init; }

    [JsonPropertyName("closed")]
    public bool Closed { get; init; }

    [JsonPropertyName("archived")]
    public bool Archived { get; init; }

    [JsonPropertyName("enableOrderBook")]
    public bool EnableOrderBook { get; init; }

    [JsonPropertyName("acceptingOrders")]
    public bool AcceptingOrders { get; init; }

    [JsonPropertyName("negRisk")]
    public bool NegRisk { get; init; }

    [JsonPropertyName("volume")]
    public string? Volume { get; init; }

    [JsonPropertyName("volumeNum")]
    public decimal VolumeNum { get; init; }

    [JsonPropertyName("liquidity")]
    public string? Liquidity { get; init; }

    [JsonPropertyName("liquidityNum")]
    public decimal LiquidityNum { get; init; }

    [JsonPropertyName("volume24hr")]
    public decimal Volume24hr { get; init; }

    [JsonPropertyName("bestBid")]
    public decimal BestBid { get; init; }

    [JsonPropertyName("bestAsk")]
    public decimal BestAsk { get; init; }

    [JsonPropertyName("lastTradePrice")]
    public decimal LastTradePrice { get; init; }

    [JsonPropertyName("spread")]
    public decimal Spread { get; init; }

    [JsonPropertyName("orderPriceMinTickSize")]
    public decimal OrderPriceMinTickSize { get; init; }

    [JsonPropertyName("orderMinSize")]
    public decimal OrderMinSize { get; init; }

    [JsonPropertyName("startDate")]
    public DateTimeOffset? StartDate { get; init; }

    [JsonPropertyName("endDate")]
    public DateTimeOffset? EndDate { get; init; }

    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    [JsonPropertyName("updatedAt")]
    public DateTimeOffset? UpdatedAt { get; init; }

    [JsonPropertyName("closedTime")]
    public string? ClosedTime { get; init; }

    [JsonPropertyName("image")]
    public string? Image { get; init; }

    [JsonPropertyName("icon")]
    public string? Icon { get; init; }

    [JsonPropertyName("groupItemTitle")]
    public string? GroupItemTitle { get; init; }

    [JsonPropertyName("oneDayPriceChange")]
    public decimal OneDayPriceChange { get; init; }

    [JsonPropertyName("oneWeekPriceChange")]
    public decimal OneWeekPriceChange { get; init; }

    [JsonPropertyName("oneMonthPriceChange")]
    public decimal OneMonthPriceChange { get; init; }

    [JsonPropertyName("competitive")]
    public decimal Competitive { get; init; }
}
