namespace Host.Polymarket.Models;

/// <summary>
/// Normalized internal model for a Polymarket market.
/// </summary>
public sealed record PolyMarket
{
    public required string Id { get; init; }
    public required string ConditionId { get; init; }
    public required string Slug { get; init; }
    public required string Question { get; init; }
    public string? Description { get; init; }

    /// <summary>
    /// Parsed outcomes (e.g., ["Yes", "No"]).
    /// </summary>
    public IReadOnlyList<string> Outcomes { get; init; } = [];

    /// <summary>
    /// Parsed outcome prices as decimals.
    /// </summary>
    public IReadOnlyList<decimal> OutcomePrices { get; init; } = [];

    /// <summary>
    /// Parsed CLOB token IDs for WebSocket subscription.
    /// </summary>
    public IReadOnlyList<string> ClobTokenIds { get; init; } = [];

    public bool Active { get; init; }
    public bool Closed { get; init; }
    public bool AcceptingOrders { get; init; }

    public decimal Volume { get; init; }
    public decimal Liquidity { get; init; }

    public decimal BestBid { get; init; }
    public decimal BestAsk { get; init; }
    public decimal LastTradePrice { get; init; }
    public decimal Spread { get; init; }

    public decimal TickSize { get; init; }
    public decimal MinOrderSize { get; init; }

    public DateTimeOffset? StartDate { get; init; }
    public DateTimeOffset? EndDate { get; init; }
}
