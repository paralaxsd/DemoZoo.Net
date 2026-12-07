namespace DemoZoo.Net;

/// <summary>
/// Filters for <see cref="DemozooClient.SearchProductionsAsync"/>. All filters are optional
/// and combine with AND.
/// </summary>
public sealed record ProductionQuery
{
    /// <summary>Exact title, case-insensitive ("Second Reality" matches, "Second" does not).</summary>
    public string? Title { get; init; }

    /// <summary>Platform ID, see <see cref="DemozooClient.GetPlatformsAsync"/>.</summary>
    public int? Platform { get; init; }

    /// <summary>Production type ID, see <see cref="DemozooClient.GetProductionTypesAsync"/>.</summary>
    public int? ProductionType { get; init; }

    /// <summary>"production", "graphics" or "music".</summary>
    public string? Supertype { get; init; }

    /// <summary>Only productions released on or after this date (YYYY-MM-DD).</summary>
    public string? ReleasedSince { get; init; }

    /// <summary>Only productions released before this date (YYYY-MM-DD).</summary>
    public string? ReleasedBefore { get; init; }

    /// <summary>Releaser ID of an author or group.</summary>
    public int? Author { get; init; }

    /// <summary>
    /// Sort order: "release_date_date", "-release_date_date", "sortable_title", "id", "-id".
    /// </summary>
    public string? Ordering { get; init; }

    /// <summary>1-based page number.</summary>
    public int Page { get; init; } = 1;
}
