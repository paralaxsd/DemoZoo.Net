using System.ComponentModel;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using ModelContextProtocol.Server;
// ReSharper disable UnusedMember.Local

namespace DemoZoo.Net.Mcp.Tools;

/// <summary>
/// MCP tools over <see cref="DemozooClient"/>. Every tool returns compact JSON; failures come
/// back as <c>{"error": "..."}</c> instead of exceptions.
/// </summary>
[McpServerToolType]
static class DemozooTools
{
    /******************************************************************************************
     * FIELDS
     * ***************************************************************************************/
    const string ApiKeyVariable = "DEMOZOO_API_KEY";

    static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    [McpServerTool(Name = "search")]
    [Description("Fuzzy/prefix search across all Demozoo content: productions, groups, sceners, parties. " +
                 "Returns up to 10 results with type, id and display name. Works without an API key. " +
                 "Use the id with get_prod, get_releaser or get_party for details.")]
    static Task<string> Search(DemozooClient client,
        [Description("Search query, prefix match, case-insensitive.")] string query,
        [Description("Optional category: 'production', 'graphics', 'music', 'group', 'scener', 'party'.")]
        string? category = null,
        CancellationToken ct = default) =>
        RunAsync(async () =>
        {
            var hits = await client.LiveSearchAsync(query, category, ct);
            var results = hits.Select(h => new { h.Type, h.Id, Display = h.Name, ApiCall = FollowUpCall(h) });
            return new { Count = hits.Count, Results = results };
        });

    [McpServerTool(Name = "search_prod")]
    [Description("Searches demoscene productions. NOTE: the title filter is case-insensitive but exact-match " +
                 "only: 'Second Reality' finds it, 'Second' does not (use search for fuzzy lookup). " +
                 "Use get_prod for credits and placings, get_platforms / get_production_types for valid IDs.")]
    static Task<string> SearchProd(DemozooClient client,
        [Description("Exact production title (case-insensitive).")] string? title = null,
        [Description("Platform ID (see get_platforms).")] int? platform = null,
        [Description("Production type ID (see get_production_types).")] int? productionType = null,
        [Description("Supertype: 'production', 'graphics' or 'music'.")] string? supertype = null,
        [Description("Only productions released on or after this date (YYYY-MM-DD).")] string? releasedSince = null,
        [Description("Only productions released before this date (YYYY-MM-DD).")] string? releasedBefore = null,
        [Description("Author or group releaser ID.")] int? author = null,
        [Description("Sort order: 'release_date_date', '-release_date_date' (newest first), 'sortable_title', 'id', '-id'.")]
        string ordering = "-release_date_date",
        [Description("Maximum number of results to return.")] int limit = 20,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
        {
            var query = new ProductionQuery
            {
                Title = title, Platform = platform, ProductionType = productionType, Supertype = supertype,
                ReleasedSince = releasedSince, ReleasedBefore = releasedBefore, Author = author, Ordering = ordering
            };
            return Paged(await client.SearchProductionsAsync(query, ct), limit, ProductionSummaryOutput);
        });

    [McpServerTool(Name = "get_prod")]
    [Description("Gets full details of a Demozoo production by ID: credits (nick, category, role), " +
                 "competition placings (party, compo, position), download links, external links " +
                 "(Pouet, YouTube, ...), screenshot thumbnails and tags.")]
    static Task<string> GetProd(DemozooClient client,
        [Description("The Demozoo production ID.")] int id,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            await client.GetProductionAsync(id, ct) is { } production
                ? ProductionOutput(production)
                : NotFound("production", id));

    [McpServerTool(Name = "search_releaser")]
    [Description("Looks up a group or scener by exact name (case-insensitive). The API has no fuzzy name " +
                 "search: if the exact name is unknown, use search with category 'group' or 'scener'.")]
    static Task<string> SearchReleaser(DemozooClient client,
        [Description("Exact group or scener name (case-insensitive).")] string name,
        [Description("true = groups only, false = sceners only, omit = both.")] bool? isGroup = null,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () => Paged(await client.SearchReleasersAsync(name, isGroup, ct: ct), 20,
            r => new { r.Id, r.Name, r.IsGroup }));

    [McpServerTool(Name = "get_releaser")]
    [Description("Gets the profile of a group or scener: nicks/aliases, current and past members, " +
                 "group affiliations and external links (Pouet, CSDb, ...).")]
    static Task<string> GetReleaser(DemozooClient client,
        [Description("The Demozoo releaser ID.")] int id,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            await client.GetReleaserAsync(id, ct) is { } releaser
                ? ReleaserOutput(releaser)
                : NotFound("releaser", id));

    [McpServerTool(Name = "get_releaser_productions")]
    [Description("Gets the productions of a group or scener by releaser ID; the best way to browse a " +
                 "group's catalogue.")]
    static Task<string> GetReleaserProductions(DemozooClient client,
        [Description("The Demozoo releaser ID.")] int id,
        [Description("Sort order: '-release_date_date' (newest first), 'release_date_date', 'sortable_title', '-sortable_title'.")]
        string ordering = "-release_date_date",
        [Description("Maximum number of results to return.")] int limit = 30,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
        {
            var productions = await client.GetReleaserProductionsAsync(id, ordering, ct);
            var results = productions.Take(limit).Select(ProductionSummaryOutput).ToArray();
            return new { TotalCount = productions.Count, Returned = results.Length, Results = results };
        });

    [McpServerTool(Name = "search_party")]
    [Description("Searches parties by exact name (case-insensitive), e.g. 'Revision 2023'. For recurring " +
                 "events use search_party_series. Use get_party for the competitions.")]
    static Task<string> SearchParty(DemozooClient client,
        [Description("Exact party name, e.g. 'Revision 2023', 'Assembly Summer 2019'.")] string name,
        [Description("ISO country code filter, e.g. 'DE', 'FI'.")] string? countryCode = null,
        [Description("Maximum number of results to return.")] int limit = 20,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            Paged(await client.SearchPartiesAsync(name, countryCode, "-start_date_date", ct: ct), limit, PartyOutput));

    [McpServerTool(Name = "get_party")]
    [Description("Gets a party by ID: location, dates, website, series, and all competitions with their " +
                 "entry counts and top 3 entries.")]
    static Task<string> GetParty(DemozooClient client,
        [Description("The Demozoo party ID.")] int id,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            await client.GetPartyAsync(id, ct) is { } party
                ? PartyDetailOutput(party)
                : NotFound("party", id));

    [McpServerTool(Name = "search_party_series")]
    [Description("Searches recurring party series by exact name (case-insensitive), e.g. 'Revision'. " +
                 "Use get_party_series for all editions.")]
    static Task<string> SearchPartySeries(DemozooClient client,
        [Description("Exact series name, e.g. 'Revision', 'Assembly', 'Breakpoint'.")] string name,
        [Description("Maximum number of results to return.")] int limit = 20,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            Paged(await client.SearchPartySeriesAsync(name, ct: ct), limit, s => new { s.Id, s.Name, s.Website }));

    [McpServerTool(Name = "get_party_series")]
    [Description("Gets a party series by ID with all its editions (id, name, dates).")]
    static Task<string> GetPartySeries(DemozooClient client,
        [Description("The Demozoo party series ID.")] int id,
        CancellationToken ct = default) =>
        RunApiAsync(client, async () =>
            await client.GetPartySeriesAsync(id, ct) is { } series
                ? new { series.Id, series.Name, series.Website, Parties = series.Parties.Select(PartyOutput) }
                : NotFound("party series", id));

    [McpServerTool(Name = "get_platforms")]
    [Description("Lists all platforms (Amiga AGA, C64, MS-Dos, ZX Spectrum, ...) with their IDs.")]
    static Task<string> GetPlatforms(DemozooClient client, CancellationToken ct = default) =>
        RunApiAsync(client, async () => (await client.GetPlatformsAsync(ct)).Select(p => new { p.Id, p.Name }));

    [McpServerTool(Name = "get_production_types")]
    [Description("Lists all production types (Demo, 64K Intro, 4K Intro, Music, Graphics, ...) with IDs " +
                 "and supertypes.")]
    static Task<string> GetProductionTypes(DemozooClient client, CancellationToken ct = default) =>
        RunApiAsync(client, async () => await client.GetProductionTypesAsync(ct));

    static Task<string> RunApiAsync(DemozooClient client, Func<Task<object>> action) =>
        client.HasApiKey
            ? RunAsync(action)
            : Task.FromResult(Error($"The Demozoo API needs a key: set the {ApiKeyVariable} environment variable."));

    static async Task<string> RunAsync(Func<Task<object>> action)
    {
        try
        {
            return JsonSerializer.Serialize(await action(), JsonOptions);
        }
        catch (Exception e) when (e is DemozooApiException or HttpRequestException)
        {
            return Error(e.Message);
        }
    }

    static string? FollowUpCall(LiveSearchResult hit) => hit.Type switch
    {
        "production" or "graphics" or "music" => $"get_prod(id={hit.Id})",
        "group" or "scener" => $"get_releaser(id={hit.Id})",
        "party" => $"get_party(id={hit.Id})",
        _ => null
    };

    static object Paged<T>(Page<T> page, int limit, Func<T, object> selector)
    {
        var results = page.Results.Take(limit).Select(selector).ToArray();
        return new { TotalCount = page.Count, Returned = results.Length, Results = results };
    }

    static object ProductionSummaryOutput(ProductionSummary p) => new
    {
        p.Id, p.Title, p.ReleaseDate,
        Authors = Names(p.AuthorNicks), Groups = Names(p.AuthorAffiliationNicks),
        Types = Names(p.Types.Select(t => t.Name)), Platforms = Names(p.Platforms.Select(t => t.Name)),
        Tags = Names(p.Tags)
    };

    static object ProductionOutput(Production p) => new
    {
        p.Id, p.Title, p.DemozooUrl, p.ReleaseDate, p.Supertype,
        Authors = Names(p.AuthorNicks), Groups = Names(p.AuthorAffiliationNicks),
        Types = Names(p.Types.Select(t => t.Name)), Platforms = Names(p.Platforms.Select(t => t.Name)),
        Tags = Names(p.Tags),
        Credits = NullIfEmpty(p.Credits.Select(c => new { c.Nick.Name, c.Category, Role = Text(c.Role) })),
        CompetitionPlacings = NullIfEmpty(p.CompetitionPlacings.Select(PlacingOutput)),
        ReleaseParties = NullIfEmpty(p.ReleaseParties.Select(r => new { r.Id, r.Name })),
        InvitationParties = NullIfEmpty(p.InvitationParties.Select(r => new { r.Id, r.Name })),
        DownloadLinks = LinksOutput(p.DownloadLinks), ExternalLinks = LinksOutput(p.ExternalLinks),
        Screenshots = Names(p.Screenshots.Select(s => s.ThumbnailUrl))
    };

    static object PlacingOutput(CompetitionPlacing placing) => new
    {
        Party = placing.Competition.Party?.Name, PartyId = placing.Competition.Party?.Id,
        Compo = placing.Competition.Name, placing.Position, Score = Text(placing.Score)
    };

    static object ReleaserOutput(Releaser r) => new
    {
        r.Id, r.Name, r.IsGroup, r.DemozooUrl,
        Nicks = NullIfEmpty(r.Nicks.Select(n => new { n.Name, Abbreviation = Text(n.Abbreviation) })),
        Members = NullIfEmpty(r.Members.Select(m => new { m.Member.Id, m.Member.Name, m.IsCurrent })),
        MemberOf = NullIfEmpty(r.MemberOf.Select(m => new { m.Group.Id, m.Group.Name, m.IsCurrent })),
        ExternalLinks = LinksOutput(r.ExternalLinks)
    };

    static object PartyOutput(PartySummary p) => new
    {
        p.Id, p.Name, Tagline = Text(p.Tagline), p.StartDate, p.EndDate, p.Location, p.CountryCode,
        p.IsOnline, p.Website
    };

    static object PartyDetailOutput(Party p) => new
    {
        p.Id, p.Name, Tagline = Text(p.Tagline), p.StartDate, p.EndDate, p.Location, p.CountryCode,
        p.IsOnline, p.Website, p.DemozooUrl, Series = p.PartySeries?.Name, SeriesId = p.PartySeries?.Id,
        Competitions = NullIfEmpty(p.Competitions.Select(CompetitionOutput)),
        Invitations = NullIfEmpty(p.Invitations.Select(i => new { i.Id, i.Title })),
        ExternalLinks = LinksOutput(p.ExternalLinks)
    };

    static object CompetitionOutput(Competition c) => new
    {
        c.Id, c.Name, EntryCount = c.Results.Count,
        Top = NullIfEmpty(c.Results.Take(3).Select(r => new
        {
            r.Position, r.Production.Id, r.Production.Title, Authors = Names(r.Production.AuthorNicks)
        }))
    };

    static object[]? LinksOutput(IReadOnlyList<Link> links) =>
        NullIfEmpty(links.Select(l => (object)new { Type = l.LinkClass, l.Url }));

    static string[]? Names(IEnumerable<Nick> nicks) => Names(nicks.Select(n => n.Name));

    static string[]? Names(IEnumerable<string?> names) => NullIfEmpty(names.OfType<string>());

    static T[]? NullIfEmpty<T>(IEnumerable<T> items) => items.ToArray() is { Length: > 0 } array ? array : null;

    static string? Text(string? value) => string.IsNullOrEmpty(value) ? null : value;

    static object NotFound(string kind, int id) => new { Error = $"No {kind} with id {id}." };

    static string Error(string message) => JsonSerializer.Serialize(new { Error = message }, JsonOptions);
}
