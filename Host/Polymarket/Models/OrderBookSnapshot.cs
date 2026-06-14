namespace Host.Polymarket.Models;

/// <summary>
/// Price/size level in the order book.
/// </summary>
public sealed record OrderBookLevel(decimal Price, decimal Size);

/// <summary>
/// Normalized order book snapshot for a market.
/// </summary>
public sealed record OrderBookSnapshot
{
    public required string AssetId { get; init; }
    public required string Market { get; init; }
    public required DateTimeOffset Timestamp { get; init; }

    public string? Hash { get; init; }

    public IReadOnlyList<OrderBookLevel> Bids { get; init; } = [];
    public IReadOnlyList<OrderBookLevel> Asks { get; init; } = [];

    public decimal? TickSize { get; init; }
    public decimal? MinOrderSize { get; init; }

    /// <summary>
    /// Best bid price (highest bid).
    /// </summary>
    public decimal? BestBid => Bids.Count > 0 ? Bids[0].Price : null;

    /// <summary>
    /// Best ask price (lowest ask).
    /// </summary>
    public decimal? BestAsk => Asks.Count > 0 ? Asks[0].Price : null;

    /// <summary>
    /// Spread between best ask and best bid.
    /// </summary>
    public decimal? Spread => BestAsk.HasValue && BestBid.HasValue
        ? BestAsk.Value - BestBid.Value
        : null;
}
