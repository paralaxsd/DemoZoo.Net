using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace DemoZoo.Net;

/// <summary>
/// Typed client for the Demozoo API (<c>https://demozoo.org/api/v1/</c>) and the demozoo.org
/// live search. The API requires a key, sent as <c>Authorization: Api-Key &lt;token&gt;</c>;
/// the live search works without one.
/// </summary>
public sealed partial class DemozooClient
{
    /******************************************************************************************
     * INTERNAL TYPES
     * ***************************************************************************************/
    sealed record LiveSearchHit(string Type, string Url, string Value, LiveSearchThumbnail? Thumbnail);

    sealed record LiveSearchThumbnail(string? Url);

    /******************************************************************************************
     * FIELDS
     * ***************************************************************************************/
    const string ApiPath = "api/v1/";

    readonly HttpClient _httpClient;
    readonly Uri _baseAddress;
    readonly string? _apiKey;

    static readonly Uri DefaultBaseAddress = new("https://demozoo.org/");
    static readonly JsonSerializerOptions JsonOptions =
        new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };
    static readonly ProductInfoHeaderValue UserAgent = new("DemoZoo.Net", ThisAssembly.AssemblyVersion);

    /******************************************************************************************
     * PROPERTIES
     * ***************************************************************************************/
    /// <summary>Whether an API key was configured. Without one, only the live search works.</summary>
    public bool HasApiKey => _apiKey is { };

    /******************************************************************************************
     * CONSTRUCTORS
     * ***************************************************************************************/
    /// <param name="httpClient">
    /// The client to send requests with. Its <see cref="HttpClient.BaseAddress"/> is used if set,
    /// otherwise <c>https://demozoo.org/</c>. Enable automatic decompression on its handler.
    /// </param>
    /// <param name="apiKey">The Demozoo API key, or <see langword="null"/> for live search only.</param>
    public DemozooClient(HttpClient httpClient, string? apiKey = null)
    {
        _httpClient = httpClient;
        _baseAddress = httpClient.BaseAddress ?? DefaultBaseAddress;
        _apiKey = string.IsNullOrWhiteSpace(apiKey) ? null : apiKey.Trim();
    }

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    /// <summary>Searches productions. Returns one page of up to 100 results.</summary>
    public Task<Page<ProductionSummary>> SearchProductionsAsync(
        ProductionQuery query, CancellationToken ct = default) =>
        GetAsync<Page<ProductionSummary>>(BuildApiPath("productions/",
            ("title", query.Title), ("platform", query.Platform),
            ("production_type", query.ProductionType), ("supertype", query.Supertype),
            ("released_since", query.ReleasedSince), ("released_before", query.ReleasedBefore),
            ("author", query.Author), ("ordering", query.Ordering), PageParameter(query.Page)), ct);

    /// <summary>Gets a production with credits, placings, links and screenshots.</summary>
    /// <returns>The production, or <see langword="null"/> if no production has this ID.</returns>
    public Task<Production?> GetProductionAsync(int id, CancellationToken ct = default) =>
        FindAsync<Production>(BuildApiPath($"productions/{id}/"), ct);

    /// <summary>Looks up groups and sceners by exact name (case-insensitive).</summary>
    /// <param name="name">The exact name.</param>
    /// <param name="isGroup"><see langword="true"/> for groups only, <see langword="false"/> for sceners only.</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<Page<ReleaserSummary>> SearchReleasersAsync(
        string name, bool? isGroup = null, int page = 1, CancellationToken ct = default) =>
        GetAsync<Page<ReleaserSummary>>(BuildApiPath("releasers/",
            ("name", name), ("is_group", isGroup), PageParameter(page)), ct);

    /// <summary>Gets the profile of a group or scener.</summary>
    /// <returns>The releaser, or <see langword="null"/> if no releaser has this ID.</returns>
    public Task<Releaser?> GetReleaserAsync(int id, CancellationToken ct = default) =>
        FindAsync<Releaser>(BuildApiPath($"releasers/{id}/"), ct);

    /// <summary>Gets all productions of a group or scener (not paged).</summary>
    /// <param name="id">The releaser ID.</param>
    /// <param name="ordering">"release_date_date", "-release_date_date", "sortable_title", "-sortable_title".</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<IReadOnlyList<ProductionSummary>> GetReleaserProductionsAsync(
        int id, string? ordering = null, CancellationToken ct = default) =>
        GetAsync<IReadOnlyList<ProductionSummary>>(
            BuildApiPath($"releasers/{id}/productions/", ("ordering", ordering)), ct);

    /// <summary>Searches parties by exact name (case-insensitive).</summary>
    /// <param name="name">The exact name, e.g. "Revision 2023"; <see langword="null"/> for all.</param>
    /// <param name="countryCode">ISO country code filter, e.g. "DE".</param>
    /// <param name="ordering">Sort order, e.g. "-start_date_date".</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<Page<PartySummary>> SearchPartiesAsync(string? name, string? countryCode = null,
        string? ordering = null, int page = 1, CancellationToken ct = default) =>
        GetAsync<Page<PartySummary>>(BuildApiPath("parties/", ("name", name),
            ("country_code", countryCode), ("ordering", ordering), PageParameter(page)), ct);

    /// <summary>Gets a party with its competitions and results.</summary>
    /// <returns>The party, or <see langword="null"/> if no party has this ID.</returns>
    public Task<Party?> GetPartyAsync(int id, CancellationToken ct = default) =>
        FindAsync<Party>(BuildApiPath($"parties/{id}/"), ct);

    /// <summary>Searches party series by exact name (case-insensitive).</summary>
    /// <param name="name">The exact name, e.g. "Revision"; <see langword="null"/> for all.</param>
    /// <param name="page">1-based page number.</param>
    /// <param name="ct">Cancellation token.</param>
    public Task<Page<PartySeriesSummary>> SearchPartySeriesAsync(
        string? name = null, int page = 1, CancellationToken ct = default) =>
        GetAsync<Page<PartySeriesSummary>>(
            BuildApiPath("party_series/", ("name", name), PageParameter(page)), ct);

    /// <summary>Gets a party series with all its editions.</summary>
    /// <returns>The series, or <see langword="null"/> if no series has this ID.</returns>
    public Task<PartySeries?> GetPartySeriesAsync(int id, CancellationToken ct = default) =>
        FindAsync<PartySeries>(BuildApiPath($"party_series/{id}/"), ct);

    /// <summary>Gets all platforms.</summary>
    public Task<IReadOnlyList<Platform>> GetPlatformsAsync(CancellationToken ct = default) =>
        GetAllPagesAsync<Platform>(BuildApiPath("platforms/"), ct);

    /// <summary>Gets all production types.</summary>
    public Task<IReadOnlyList<ProductionType>> GetProductionTypesAsync(CancellationToken ct = default) =>
        GetAllPagesAsync<ProductionType>(BuildApiPath("production_types/"), ct);

    /// <summary>
    /// Fuzzy prefix search across productions, groups, sceners and parties, as used by the
    /// demozoo.org search box. Returns at most 10 hits and needs no API key.
    /// </summary>
    /// <param name="query">Search text.</param>
    /// <param name="category">"production", "graphics", "music", "group", "scener" or "party".</param>
    /// <param name="ct">Cancellation token.</param>
    public async Task<IReadOnlyList<LiveSearchResult>> LiveSearchAsync(
        string query, string? category = null, CancellationToken ct = default)
    {
        var path = BuildPath("search/live/", [("q", query), ("category", category)]);
        var hits = await GetAsync<IReadOnlyList<LiveSearchHit>>(path, ct);
        return [.. hits.Select(ToLiveSearchResult)];
    }

    /// <summary>
    /// Creates a client with its own <see cref="HttpClient"/> and automatic decompression.
    /// Prefer the constructor with a shared or factory-managed client in long-running apps.
    /// </summary>
    /// <param name="apiKey">The Demozoo API key, or <see langword="null"/> for live search only.</param>
    public static DemozooClient Create(string? apiKey = null)
    {
        var handler = new HttpClientHandler { AutomaticDecompression = DecompressionMethods.All };
        return new(new HttpClient(handler), apiKey);
    }

    async Task<T?> FindAsync<T>(string path, CancellationToken ct) where T : class
    {
        using var response = await SendAsync(path, ct);
        if (response.StatusCode is HttpStatusCode.NotFound) return null;
        return await ReadAsync<T>(response, ct);
    }

    async Task<IReadOnlyList<T>> GetAllPagesAsync<T>(string path, CancellationToken ct)
    {
        var items = new List<T>();
        for (string? next = path; next is { };)
        {
            var page = await GetAsync<Page<T>>(next, ct);
            items.AddRange(page.Results);
            next = page.Next;
        }

        return items;
    }

    async Task<T> GetAsync<T>(string pathOrUrl, CancellationToken ct)
    {
        using var response = await SendAsync(pathOrUrl, ct);
        return await ReadAsync<T>(response, ct);
    }

    Task<HttpResponseMessage> SendAsync(string pathOrUrl, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_baseAddress, pathOrUrl));
        if (_apiKey is { }) request.Headers.Authorization = new("Api-Key", _apiKey);
        if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0) request.Headers.UserAgent.Add(UserAgent);
        return _httpClient.SendAsync(request, ct);
    }

    LiveSearchResult ToLiveSearchResult(LiveSearchHit hit)
    {
        var match = TrailingIdPattern().Match(hit.Url);
        var id = match.Success ? int.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        return new(hit.Type, id, hit.Value, new Uri(_baseAddress, hit.Url).ToString(), hit.Thumbnail?.Url);
    }

    static (string, object?) PageParameter(int page) => ("page", page > 1 ? page : null);

    static string BuildApiPath(string resource, params (string Key, object? Value)[] parameters) =>
        BuildPath(ApiPath + resource, [("format", "json"), .. parameters]);

    static string BuildPath(string resource, (string Key, object? Value)[] parameters)
    {
        var query = parameters
            .Where(p => p.Value is { })
            .Select(p => $"{p.Key}={Uri.EscapeDataString(FormatValue(p.Value!))}");
        return $"{resource}?{string.Join("&", query)}";
    }

    static string FormatValue(object value) => value is bool flag
        ? (flag ? "true" : "false")
        : Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";

    static async Task<T> ReadAsync<T>(HttpResponseMessage response, CancellationToken ct)
    {
        if (!response.IsSuccessStatusCode) throw await CreateExceptionAsync(response, ct);

        var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
        return result ?? throw new DemozooApiException(response.StatusCode, "Empty response", RequestUrl(response));
    }

    static async Task<DemozooApiException> CreateExceptionAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await response.Content.ReadAsStringAsync(ct);
        return new(response.StatusCode, TryReadDetail(body), RequestUrl(response));
    }

    static string? TryReadDetail(string body)
    {
        try
        {
            using var document = JsonDocument.Parse(body);
            var root = document.RootElement;
            return root.ValueKind is JsonValueKind.Object && root.TryGetProperty("detail", out var detail)
                ? detail.GetString()
                : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    static string RequestUrl(HttpResponseMessage response) =>
        response.RequestMessage?.RequestUri?.ToString() ?? "";

    [GeneratedRegex(@"/(\d+)/?$")]
    private static partial Regex TrailingIdPattern();
}
