using System.Net;
using System.Reflection;
using System.Text;

namespace DemoZoo.Net.Tests;

/// <summary>
/// Answers requests by exact URL with canned JSON from the embedded <c>Fixtures</c> folder and
/// records every request it sees.
/// </summary>
sealed class FakeDemozooHandler : HttpMessageHandler
{
    /******************************************************************************************
     * FIELDS
     * ***************************************************************************************/
    readonly Dictionary<string, (HttpStatusCode Status, string Body)> _responses = [];

    /******************************************************************************************
     * PROPERTIES
     * ***************************************************************************************/
    /// <summary>All requests sent through this handler, in order.</summary>
    public List<HttpRequestMessage> Requests { get; } = [];

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    /// <summary>Answers <paramref name="url"/> with the named fixture file.</summary>
    public FakeDemozooHandler WithFixture(string url, string fixture) =>
        WithResponse(url, HttpStatusCode.OK, ReadFixture(fixture));

    /// <summary>Answers <paramref name="url"/> with the given status and body.</summary>
    public FakeDemozooHandler WithResponse(string url, HttpStatusCode status, string body)
    {
        _responses[url] = (status, body);
        return this;
    }

    /// <summary>Creates a client that sends through this handler.</summary>
    public DemozooClient CreateClient(string? apiKey = "test-key") => new(new HttpClient(this), apiKey);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        Requests.Add(request);
        var url = request.RequestUri!.AbsoluteUri;
        if (!_responses.TryGetValue(url, out var response))
            throw new InvalidOperationException($"Unexpected request: {url}");

        return Task.FromResult(new HttpResponseMessage(response.Status)
        {
            RequestMessage = request,
            Content = new StringContent(response.Body, Encoding.UTF8, "application/json")
        });
    }

    static string ReadFixture(string name)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using var stream = assembly.GetManifestResourceStream($"DemoZoo.Net.Tests.Fixtures.{name}")
            ?? throw new ArgumentException($"Unknown fixture: {name}", nameof(name));
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
