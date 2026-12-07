namespace DemoZoo.Net;

/// <summary>
/// One page of a paged Demozoo list endpoint (100 items per page).
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record Page<T>
{
    /// <summary>Total number of matching items across all pages.</summary>
    public int Count { get; init; }

    /// <summary>API URL of the next page, or <see langword="null"/> on the last page.</summary>
    public string? Next { get; init; }

    /// <summary>API URL of the previous page, or <see langword="null"/> on the first page.</summary>
    public string? Previous { get; init; }

    /// <summary>The items on this page.</summary>
    public IReadOnlyList<T> Results { get; init; } = [];
}

/// <summary>
/// A platform such as "Amiga AGA", "Commodore 64" or "MS-Dos".
/// </summary>
public sealed record Platform
{
    /// <summary>Demozoo platform ID.</summary>
    public int Id { get; init; }

    /// <summary>Display name.</summary>
    public string Name { get; init; } = "";
}

/// <summary>
/// A production type such as "Demo", "64K Intro" or "Music".
/// </summary>
public sealed record ProductionType
{
    /// <summary>Demozoo production type ID.</summary>
    public int Id { get; init; }

    /// <summary>Display name.</summary>
    public string Name { get; init; } = "";

    /// <summary>"production", "graphics" or "music".</summary>
    public string? Supertype { get; init; }
}

/// <summary>
/// An external or download link, classified by Demozoo's link class (e.g. "PouetProduction").
/// </summary>
public sealed record Link
{
    /// <summary>Demozoo's link classification, e.g. "BaseUrl", "PouetProduction", "YoutubeVideo".</summary>
    public string LinkClass { get; init; } = "";

    /// <summary>The target URL.</summary>
    public string Url { get; init; } = "";
}

/// <summary>
/// A screenshot of a production in three sizes.
/// </summary>
public sealed record Screenshot
{
    /// <summary>Full-size image URL.</summary>
    public string? OriginalUrl { get; init; }

    /// <summary>Width of the full-size image in pixels.</summary>
    public int? OriginalWidth { get; init; }

    /// <summary>Height of the full-size image in pixels.</summary>
    public int? OriginalHeight { get; init; }

    /// <summary>Medium-size (about 400 px wide) image URL.</summary>
    public string? StandardUrl { get; init; }

    /// <summary>Thumbnail (about 200 px wide) image URL.</summary>
    public string? ThumbnailUrl { get; init; }
}

/// <summary>
/// A group or scener as it appears in search results and references.
/// </summary>
public record ReleaserSummary
{
    /// <summary>Demozoo releaser ID.</summary>
    public int Id { get; init; }

    /// <summary>Primary name.</summary>
    public string Name { get; init; } = "";

    /// <summary>
    /// <see langword="true"/> for a group, <see langword="false"/> for a scener,
    /// <see langword="null"/> where Demozoo omits it (e.g. group members).
    /// </summary>
    public bool? IsGroup { get; init; }
}

/// <summary>
/// The full profile of a group or scener.
/// </summary>
public sealed record Releaser : ReleaserSummary
{
    /// <summary>Web page on demozoo.org.</summary>
    public string? DemozooUrl { get; init; }

    /// <summary>All names and aliases.</summary>
    public IReadOnlyList<Nick> Nicks { get; init; } = [];

    /// <summary>Groups this releaser is or was a member of.</summary>
    public IReadOnlyList<GroupMembership> MemberOf { get; init; } = [];

    /// <summary>Current and former members (groups only).</summary>
    public IReadOnlyList<Membership> Members { get; init; } = [];

    /// <summary>Links to Pouet, CSDb, social media and the like.</summary>
    public IReadOnlyList<Link> ExternalLinks { get; init; } = [];
}

/// <summary>
/// A name a releaser is known by.
/// </summary>
public sealed record Nick
{
    /// <summary>The name.</summary>
    public string Name { get; init; } = "";

    /// <summary>Short form, often empty.</summary>
    public string? Abbreviation { get; init; }

    /// <summary>The releaser behind this nick, where the API includes it.</summary>
    public ReleaserSummary? Releaser { get; init; }

    /// <summary>Whether this is the releaser's primary nick (releaser detail only).</summary>
    public bool? IsPrimaryNick { get; init; }

    /// <summary>Spelling variants (releaser detail only).</summary>
    public IReadOnlyList<string> Variants { get; init; } = [];
}

/// <summary>
/// A member of a group.
/// </summary>
public sealed record Membership
{
    /// <summary>The member.</summary>
    public ReleaserSummary Member { get; init; } = new();

    /// <summary>Whether the membership is current.</summary>
    public bool IsCurrent { get; init; }
}

/// <summary>
/// A group a releaser belongs or belonged to.
/// </summary>
public sealed record GroupMembership
{
    /// <summary>The group.</summary>
    public ReleaserSummary Group { get; init; } = new();

    /// <summary>Whether the membership is current.</summary>
    public bool IsCurrent { get; init; }
}

/// <summary>
/// A production as it appears in lists and search results.
/// </summary>
public record ProductionSummary
{
    /// <summary>Demozoo production ID.</summary>
    public int Id { get; init; }

    /// <summary>Title.</summary>
    public string Title { get; init; } = "";

    /// <summary>Web page on demozoo.org.</summary>
    public string? DemozooUrl { get; init; }

    /// <summary>Credited authors (groups or sceners).</summary>
    public IReadOnlyList<Nick> AuthorNicks { get; init; } = [];

    /// <summary>Groups the authors released it under ("X of Y").</summary>
    public IReadOnlyList<Nick> AuthorAffiliationNicks { get; init; } = [];

    /// <summary>Release date, possibly partial: "1993", "1993-10" or "1993-10-07".</summary>
    public string? ReleaseDate { get; init; }

    /// <summary>"production", "graphics" or "music".</summary>
    public string? Supertype { get; init; }

    /// <summary>Platforms it runs on.</summary>
    public IReadOnlyList<Platform> Platforms { get; init; } = [];

    /// <summary>Production types, e.g. Demo or 4K Intro.</summary>
    public IReadOnlyList<ProductionType> Types { get; init; } = [];

    /// <summary>Free-form tags.</summary>
    public IReadOnlyList<string> Tags { get; init; } = [];
}

/// <summary>
/// The full record of a production.
/// </summary>
public sealed record Production : ProductionSummary
{
    /// <summary>Who did what.</summary>
    public IReadOnlyList<Credit> Credits { get; init; } = [];

    /// <summary>Download links.</summary>
    public IReadOnlyList<Link> DownloadLinks { get; init; } = [];

    /// <summary>Links to Pouet, YouTube, archives and the like.</summary>
    public IReadOnlyList<Link> ExternalLinks { get; init; } = [];

    /// <summary>Parties it was released at outside a competition.</summary>
    public IReadOnlyList<PartySummary> ReleaseParties { get; init; } = [];

    /// <summary>Competition results.</summary>
    public IReadOnlyList<CompetitionPlacing> CompetitionPlacings { get; init; } = [];

    /// <summary>Parties this production is an invitation for.</summary>
    public IReadOnlyList<PartySummary> InvitationParties { get; init; } = [];

    /// <summary>Screenshots.</summary>
    public IReadOnlyList<Screenshot> Screenshots { get; init; } = [];
}

/// <summary>
/// One credit line of a production.
/// </summary>
public sealed record Credit
{
    /// <summary>The credited nick.</summary>
    public Nick Nick { get; init; } = new();

    /// <summary>"Code", "Graphics", "Music", "Text" or "Other".</summary>
    public string Category { get; init; } = "";

    /// <summary>Free-form role detail, often empty.</summary>
    public string? Role { get; init; }
}

/// <summary>
/// A production's result in a competition.
/// </summary>
public sealed record CompetitionPlacing
{
    /// <summary>Numeric position used for sorting.</summary>
    public int? Position { get; init; }

    /// <summary>Displayed ranking, e.g. "1" or "", as text.</summary>
    public string? Ranking { get; init; }

    /// <summary>Score as text, often empty.</summary>
    public string? Score { get; init; }

    /// <summary>The competition.</summary>
    public CompetitionSummary Competition { get; init; } = new();
}

/// <summary>
/// A competition as referenced from a placing.
/// </summary>
public sealed record CompetitionSummary
{
    /// <summary>Demozoo competition ID.</summary>
    public int Id { get; init; }

    /// <summary>Competition name, e.g. "PC Demo".</summary>
    public string Name { get; init; } = "";

    /// <summary>The party it was held at.</summary>
    public PartySummary? Party { get; init; }
}

/// <summary>
/// A competition with its full result list, as part of a party.
/// </summary>
public sealed record Competition
{
    /// <summary>Demozoo competition ID.</summary>
    public int Id { get; init; }

    /// <summary>Web page on demozoo.org.</summary>
    public string? DemozooUrl { get; init; }

    /// <summary>Competition name, e.g. "PC Demo".</summary>
    public string Name { get; init; } = "";

    /// <summary>Date it was shown, possibly partial.</summary>
    public string? ShownDate { get; init; }

    /// <summary>Platform restriction, if any.</summary>
    public Platform? Platform { get; init; }

    /// <summary>Production type restriction, if any.</summary>
    public ProductionType? ProductionType { get; init; }

    /// <summary>Entries in ranking order.</summary>
    public IReadOnlyList<CompetitionResult> Results { get; init; } = [];
}

/// <summary>
/// One entry of a competition.
/// </summary>
public sealed record CompetitionResult
{
    /// <summary>Numeric position used for sorting.</summary>
    public int? Position { get; init; }

    /// <summary>Displayed ranking as text.</summary>
    public string? Ranking { get; init; }

    /// <summary>Score as text, often empty.</summary>
    public string? Score { get; init; }

    /// <summary>The entry.</summary>
    public ProductionSummary Production { get; init; } = new();
}

/// <summary>
/// A party as it appears in lists and references.
/// </summary>
public record PartySummary
{
    /// <summary>Demozoo party ID.</summary>
    public int Id { get; init; }

    /// <summary>Name, e.g. "Revision 2023".</summary>
    public string Name { get; init; } = "";

    /// <summary>Web page on demozoo.org.</summary>
    public string? DemozooUrl { get; init; }

    /// <summary>Tagline, often empty.</summary>
    public string? Tagline { get; init; }

    /// <summary>Start date, possibly partial.</summary>
    public string? StartDate { get; init; }

    /// <summary>End date, possibly partial.</summary>
    public string? EndDate { get; init; }

    /// <summary>Location as text.</summary>
    public string? Location { get; init; }

    /// <summary>Whether it was an online event.</summary>
    public bool IsOnline { get; init; }

    /// <summary>ISO country code, e.g. "DE".</summary>
    public string? CountryCode { get; init; }

    /// <summary>Latitude of the venue.</summary>
    public double? Latitude { get; init; }

    /// <summary>Longitude of the venue.</summary>
    public double? Longitude { get; init; }

    /// <summary>Party website.</summary>
    public string? Website { get; init; }
}

/// <summary>
/// The full record of a party.
/// </summary>
public sealed record Party : PartySummary
{
    /// <summary>The series this edition belongs to.</summary>
    public PartySeriesSummary? PartySeries { get; init; }

    /// <summary>Invitation productions for this party.</summary>
    public IReadOnlyList<ProductionSummary> Invitations { get; init; } = [];

    /// <summary>Productions released at the party outside the competitions.</summary>
    public IReadOnlyList<ProductionSummary> Releases { get; init; } = [];

    /// <summary>Competitions with their results.</summary>
    public IReadOnlyList<Competition> Competitions { get; init; } = [];

    /// <summary>Links to CSDb, Pouet, social media and the like.</summary>
    public IReadOnlyList<Link> ExternalLinks { get; init; } = [];
}

/// <summary>
/// A recurring party, e.g. "Revision".
/// </summary>
public record PartySeriesSummary
{
    /// <summary>Demozoo party series ID.</summary>
    public int Id { get; init; }

    /// <summary>Name.</summary>
    public string Name { get; init; } = "";

    /// <summary>Web page on demozoo.org.</summary>
    public string? DemozooUrl { get; init; }

    /// <summary>Series website.</summary>
    public string? Website { get; init; }
}

/// <summary>
/// A party series with all its editions.
/// </summary>
public sealed record PartySeries : PartySeriesSummary
{
    /// <summary>All editions.</summary>
    public IReadOnlyList<PartySummary> Parties { get; init; } = [];
}

/// <summary>
/// A hit of the demozoo.org live search.
/// </summary>
/// <param name="Type">"production", "graphics", "music", "group", "scener", "party" or "bbs".</param>
/// <param name="Id">The ID in the type's API resource, 0 if it could not be parsed.</param>
/// <param name="Name">Display text, e.g. "Second Reality - Future Crew".</param>
/// <param name="DemozooUrl">Absolute web page URL.</param>
/// <param name="ThumbnailUrl">Thumbnail image URL, if any.</param>
public sealed record LiveSearchResult(
    string Type, int Id, string Name, string DemozooUrl, string? ThumbnailUrl);
