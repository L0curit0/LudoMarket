namespace Host.Telegram;

/// <summary>
/// Service for sending notifications via Telegram bot.
/// </summary>
public interface ITelegramNotificationService
{
    /// <summary>
    /// Sends a text message to the configured chat.
    /// </summary>
    /// <param name="message">Message text (supports Markdown).</param>
    /// <param name="ct">Cancellation token.</param>
    Task SendMessageAsync(string message, CancellationToken ct = default);
}
