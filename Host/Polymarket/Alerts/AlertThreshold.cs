namespace Host.Polymarket.Alerts;

/// <summary>
/// Threshold configuration for price change alerts.
/// </summary>
/// <param name="Window">Time window to measure price change over.</param>
/// <param name="PercentageChange">Percentage change threshold to trigger alert.</param>
public record AlertThreshold(TimeSpan Window, decimal PercentageChange);
