using System.Collections.Concurrent;

namespace Host.Polymarket.Alerts;

/// <summary>
/// Tracks price history for a single outcome using reference prices per time window.
/// </summary>
public class PriceTracker
{
    private readonly ConcurrentDictionary<TimeSpan, (decimal Price, DateTimeOffset CapturedAt)> _windowPrices = new();

    /// <summary>
    /// Updates reference prices for windows where needed.
    /// </summary>
    /// <param name="price">New price value (0-1 probability).</param>
    /// <param name="timestamp">Timestamp of the price update.</param>
    /// <param name="windows">Configured time windows to track.</param>
    public void UpdatePrice(decimal price, DateTimeOffset timestamp, IEnumerable<TimeSpan> windows)
    {
        foreach (var window in windows)
        {
            _windowPrices.AddOrUpdate(
                window,
                _ => (price, timestamp),
                (_, existing) => timestamp - existing.CapturedAt >= window
                    ? (price, timestamp)
                    : existing);
        }
    }

    /// <summary>
    /// Gets the reference price for a specific time window.
    /// </summary>
    public decimal? GetReferencePrice(TimeSpan window)
    {
        return _windowPrices.TryGetValue(window, out var data) ? data.Price : null;
    }

    /// <summary>
    /// Gets the full reference data (price and timestamp) for a specific time window.
    /// </summary>
    public (decimal Price, DateTimeOffset CapturedAt)? GetReferenceData(TimeSpan window)
    {
        return _windowPrices.TryGetValue(window, out var data) ? data : null;
    }

    /// <summary>
    /// Calculates the absolute percentage change from reference price to current price.
    /// Polymarket prices are 0-1 probabilities, so this returns absolute percentage points.
    /// Example: 0.02 → 0.03 = 1% absolute change
    /// </summary>
    /// <param name="currentPrice">Current price (0-1 probability).</param>
    /// <param name="window">Time window to compare against.</param>
    /// <returns>Absolute percentage change, or null if no reference exists.</returns>
    public decimal? CalculatePercentageChange(decimal currentPrice, TimeSpan window)
    {
        if (!_windowPrices.TryGetValue(window, out var reference))
            return null;

        // Absolute change: (current - reference) * 100
        // 0.02 → 0.03 = (0.03 - 0.02) * 100 = 1%
        return Math.Abs(currentPrice - reference.Price) * 100;
    }

    /// <summary>
    /// Resets all reference prices. Call after an alert is triggered to avoid cascading alerts.
    /// </summary>
    public void Reset()
    {
        _windowPrices.Clear();
    }
}
