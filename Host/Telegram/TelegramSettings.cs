namespace Host.Telegram;

/// <summary>
/// Configuration settings for Telegram bot notifications.
/// </summary>
public class TelegramSettings
{
    public const string SectionName = "Telegram";

    /// <summary>
    /// Bot token from @BotFather.
    /// </summary>
    public required string BotToken { get; set; }

    /// <summary>
    /// Chat ID of the group/channel to send alerts to.
    /// </summary>
    public required string ChatId { get; set; }

    /// <summary>
    /// Whether Telegram notifications are enabled.
    /// </summary>
    public bool Enabled { get; set; } = true;
}
