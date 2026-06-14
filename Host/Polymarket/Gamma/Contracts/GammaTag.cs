using System.Text.Json.Serialization;

namespace Host.Polymarket.Gamma.Contracts;

/// <summary>
/// Tag attached to events for categorization.
/// </summary>
public sealed record GammaTag
{
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    [JsonPropertyName("label")]
    public required string Label { get; init; }

    [JsonPropertyName("slug")]
    public required string Slug { get; init; }

    [JsonPropertyName("forceShow")]
    public bool ForceShow { get; init; }

    [JsonPropertyName("forceHide")]
    public bool ForceHide { get; init; }
}
