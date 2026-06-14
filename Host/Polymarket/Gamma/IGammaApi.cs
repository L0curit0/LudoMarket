using Host.Polymarket.Gamma.Contracts;
using Refit;

namespace Host.Polymarket.Gamma;

/// <summary>
/// Polymarket Gamma API client for market discovery and metadata.
/// Base URL: https://gamma-api.polymarket.com
/// </summary>
public interface IGammaApi
{
    /// <summary>
    /// Get events with optional filtering by tag, status, and pagination.
    /// </summary>
    /// <param name="tagSlug">Filter by tag slug (e.g., "politics", "sports").</param>
    /// <param name="active">Filter by active status.</param>
    /// <param name="closed">Filter by closed status.</param>
    /// <param name="limit">Max number of results to return.</param>
    /// <param name="offset">Offset for pagination.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>List of events matching the filters.</returns>
    [Get("/events")]
    Task<IReadOnlyList<GammaEvent>> GetEventsAsync(
        [Query("tag_slug")] string? tagSlug = null,
        [Query("active")] bool? active = null,
        [Query("closed")] bool? closed = null,
        [Query("limit")] int? limit = null,
        [Query("offset")] int? offset = null,
        CancellationToken ct = default);

    /// <summary>
    /// Get a specific event by ID.
    /// </summary>
    /// <param name="id">Event ID.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The event with nested markets.</returns>
    [Get("/events/{id}")]
    Task<GammaEvent> GetEventByIdAsync(string id, CancellationToken ct = default);
}
