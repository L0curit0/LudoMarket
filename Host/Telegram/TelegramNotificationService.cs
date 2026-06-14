using System.Net.Http.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Host.Telegram;

/// <summary>
/// Sends notifications via Telegram Bot API using HttpClient.
/// </summary>
public class TelegramNotificationService : ITelegramNotificationService
{
    private readonly ILogger<TelegramNotificationService> _logger;
    private readonly TelegramSettings _settings;
    private readonly HttpClient _httpClient;

    public TelegramNotificationService(
        ILogger<TelegramNotificationService> logger,
        IOptions<TelegramSettings> settings,
        HttpClient httpClient)
    {
        _logger = logger;
        _settings = settings.Value;
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri($"https://api.telegram.org/bot{_settings.BotToken}/");
    }

    public async Task SendMessageAsync(string message, CancellationToken ct = default)
    {
        if (!_settings.Enabled)
        {
            _logger.LogDebug("Telegram notifications disabled, skipping message");
            return;
        }

        try
        {
            var request = new SendMessageRequest
            {
                ChatId = _settings.ChatId,
                Text = message,
                ParseMode = "Markdown",
                DisableWebPagePreview = true
            };

            var response = await _httpClient.PostAsJsonAsync("sendMessage", request, ct);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Telegram API error: {StatusCode} - {Error}",
                    response.StatusCode, error);
            }
            else
            {
                _logger.LogDebug("Telegram message sent successfully");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send Telegram message");
        }
    }

    private sealed class SendMessageRequest
    {
        [JsonPropertyName("chat_id")]
        public required string ChatId { get; set; }

        [JsonPropertyName("text")]
        public required string Text { get; set; }

        [JsonPropertyName("parse_mode")]
        public string? ParseMode { get; set; }

        [JsonPropertyName("disable_web_page_preview")]
        public bool DisableWebPagePreview { get; set; }
    }
}
