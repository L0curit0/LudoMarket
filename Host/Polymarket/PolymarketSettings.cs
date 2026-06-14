namespace Host.Polymarket;

/// <summary>
/// Configuration settings for Polymarket API integration.
/// </summary>
public class PolymarketSettings
{
    public const string SectionName = "Polymarket";

    /// <summary>
    /// Base URL for the Gamma REST API.
    /// </summary>
    public required string GammaApiBaseUrl { get; set; }

    /// <summary>
    /// WebSocket URL for CLOB market channel.
    /// </summary>
    public required string ClobWebSocketUrl { get; set; }

    /// <summary>
    /// Category filters to watch with optional exclusions.
    /// </summary>
    public required List<CategoryFilter> Categories { get; set; }

    /// <summary>
    /// Delay before attempting to reconnect after WebSocket disconnect.
    /// </summary>
    public required TimeSpan ReconnectDelay { get; set; }
}

/// <summary>
/// Filter configuration for a category.
/// </summary>
public class CategoryFilter
{
    /// <summary>
    /// Category slug to include (e.g., "crypto", "politics").
    /// </summary>
    public required string Slug { get; set; }

    /// <summary>
    /// Optional list of tag slugs to exclude from this category.
    /// </summary>
    public IEnumerable<string> ExcludeSlugs { get; set; } = [];
}
