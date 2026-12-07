using System.Net;

namespace DemoZoo.Net;

/// <summary>
/// Thrown when the Demozoo API answers with a non-success status code.
/// </summary>
public sealed class DemozooApiException : Exception
{
    /******************************************************************************************
     * PROPERTIES
     * ***************************************************************************************/
    /// <summary>The HTTP status code of the response.</summary>
    public HttpStatusCode StatusCode { get; }

    /// <summary>The API's "detail" message, if the response carried one.</summary>
    public string? Detail { get; }

    /******************************************************************************************
     * CONSTRUCTORS
     * ***************************************************************************************/
    /// <param name="statusCode">The HTTP status code of the response.</param>
    /// <param name="detail">The API's "detail" message, if any.</param>
    /// <param name="url">The requested URL, for the message.</param>
    public DemozooApiException(HttpStatusCode statusCode, string? detail, string url)
        : base(BuildMessage(statusCode, detail, url))
    {
        StatusCode = statusCode;
        Detail = detail;
    }

    /******************************************************************************************
     * METHODS
     * ***************************************************************************************/
    static string BuildMessage(HttpStatusCode statusCode, string? detail, string url)
    {
        var message = $"Demozoo API returned {(int)statusCode} {statusCode} for {url}";
        if (detail is { Length: > 0 }) message += $": {detail}";
        if (statusCode is HttpStatusCode.Forbidden or HttpStatusCode.Unauthorized)
            message += ". The API requires a key (Authorization: Api-Key <token>).";
        return message;
    }
}
