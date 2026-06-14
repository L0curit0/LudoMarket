namespace Host.Polymarket.Alerts;

/// <summary>
/// Configuration for alert thresholds.
/// </summary>
public class AlertSettings
{
    public const string SectionName = "Alerts";

    /// <summary>
    /// List of thresholds defining when to trigger alerts.
    /// Each threshold pairs a time window with a percentage change.
    /// </summary>
    public List<AlertThreshold> Thresholds { get; set; } = [];

    /// <summary>
    /// Cooldown period after sending an alert for an event.
    /// No alerts will be sent for the same event during this period.
    /// </summary>
    public TimeSpan EventCooldown { get; set; } = TimeSpan.FromMinutes(15);
}
