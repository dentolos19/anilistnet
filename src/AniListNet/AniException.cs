using System.Net;

namespace AniListNet;

public class AniException : Exception
{
    public string ActualRequestBody { get; }
    public string ActualResponseBody { get; }
    public HttpStatusCode StatusCode { get; }

    /// <summary>
    /// How long to wait before sending another request, when AniList reports it.
    /// </summary>
    public TimeSpan? RetryAfter { get; }

    internal AniException(string message, string actualRequestBody, string actualResponseBody,
        HttpStatusCode statusCode, TimeSpan? retryAfter = null) : base(message)
    {
        ActualRequestBody = actualRequestBody;
        ActualResponseBody = actualResponseBody;
        StatusCode = statusCode;
        RetryAfter = retryAfter;
    }
}
