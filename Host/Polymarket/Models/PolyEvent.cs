namespace Host.Polymarket.Models;

/// <summary>
/// Normalized internal model for a Polymarket event.
/// </summary>
public sealed record PolyEvent
{
    public required string Id { get; init; }
    public required string Slug { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public string? Category { get; init; }

    public bool Active { get; init; }
    public bool Closed { get; init; }

    public decimal Volume { get; init; }
    public decimal Liquidity { get; init; }
    public decimal Volume24hr { get; init; }

    public DateTimeOffset? StartDate { get; init; }
    public DateTimeOffset? EndDate { get; init; }

    public string? Image { get; init; }

    public IReadOnlyList<PolyMarket> Markets { get; init; } = [];
    public IReadOnlyList<string> Tags { get; init; } = [];
}
