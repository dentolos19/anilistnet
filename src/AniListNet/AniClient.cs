using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using AniListNet.Helpers;
using AniListNet.Objects;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AniListNet;

/// <summary>
/// Sends requests to the AniList API. Reuse one instance, because each one owns its connections.
/// </summary>
public partial class AniClient : IDisposable
{
    private readonly HttpClient _client;
    private readonly Uri _url = new("https://graphql.anilist.co");
    private AuthenticationHeaderValue? _authorization;

    public bool IsAuthenticated { get; private set; }

    /// <summary>
    /// Raised after every response that reports the rate limit, including rejected requests.
    /// </summary>
    public event EventHandler<AniRateEventArgs>? RateChanged;

    public AniClient() : this(new HttpClientHandler())
    {
    }

    internal AniClient(HttpMessageHandler handler)
    {
        _client = new HttpClient(handler);
    }

    /// <summary>
    /// Authenticates with the given access token and returns whether AniList accepted it.
    /// Any other failure throws and keeps the previous authentication.
    /// </summary>
    public Task<bool> TryAuthenticateAsync(string token)
    {
        return TryAuthenticateAsync(token, CancellationToken.None);
    }

    /// <inheritdoc cref="TryAuthenticateAsync(string)"/>
    public async Task<bool> TryAuthenticateAsync(string token, CancellationToken cancellationToken)
    {
        var authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            var selection = new GqlSelection("Viewer", new GqlSelection[] { new("id") });
            _ = await SendRequestAsync(selection, false, authorization, cancellationToken);
        }
        catch (AniException exception) when (IsTokenRejected(exception))
        {
            _authorization = null;
            IsAuthenticated = false;
            return false;
        }

        _authorization = authorization;
        IsAuthenticated = true;
        return true;
    }

    /// <summary>
    /// Closes the connections of this client.
    /// </summary>
    public void Dispose()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
    }

    private static bool IsTokenRejected(AniException exception)
    {
        // AniList answers an invalid or revoked token with 400, which it also uses for invalid queries.
        return exception.StatusCode == HttpStatusCode.Unauthorized ||
               (exception.StatusCode == HttpStatusCode.BadRequest &&
                exception.Message.Contains("Invalid token", StringComparison.OrdinalIgnoreCase));
    }

    private Task<JToken> PostRequestAsync(GqlSelection selection, CancellationToken cancellationToken)
    {
        return SendRequestAsync(selection, false, _authorization, cancellationToken);
    }

    private Task<JToken> PostMutationAsync(GqlSelection selection, CancellationToken cancellationToken)
    {
        return SendRequestAsync(selection, true, _authorization, cancellationToken);
    }

    private async Task<JToken> SendRequestAsync(GqlSelection selection, bool isMutation,
        AuthenticationHeaderValue? authorization, CancellationToken cancellationToken)
    {
        // Build request
        var query = (isMutation ? "mutation" : string.Empty) + selection;
        var body = new JObject { ["query"] = query }.ToString(Formatting.None);
        using var request = new HttpRequestMessage(HttpMethod.Post, _url);
        request.Content = new StringContent(body, Encoding.UTF8, "application/json");
        request.Headers.Authorization = authorization;

        // Send request
        using var response = await _client.SendAsync(request, cancellationToken);
        var responseText = await response.Content.ReadAsStringAsync();

        // Check rate limit
        var retryAfter = GetRetryAfter(response);
        NotifyRateLimit(response, retryAfter);

        // Parse response
        var responseJson = GqlParser.ParseResponse(responseText);
        var data = responseJson?["data"] as JObject;
        var errors = responseJson?["errors"] as JArray;
        var hasData = data is not null &&
                      (errors is not { Count: > 0 } || data.PropertyValues().Any(value => value.Type != JTokenType.Null));
        if (response.IsSuccessStatusCode && hasData)
            return data!;

        var message = (errors?.FirstOrDefault() as JObject)?["message"]?.ToString();
        throw new AniException
        (
            string.IsNullOrEmpty(message)
                ? $"AniList returned an unexpected response with status code {(int)response.StatusCode}."
                : message,
            query,
            responseText,
            response.StatusCode,
            retryAfter
        );
    }

    private static TimeSpan? GetRetryAfter(HttpResponseMessage response)
    {
        var header = response.Headers.RetryAfter;
        var delay = header?.Delta ?? header?.Date - DateTimeOffset.UtcNow;
        return delay < TimeSpan.Zero ? TimeSpan.Zero : delay;
    }

    private static int? GetHeaderNumber(HttpResponseMessage response, string name)
    {
        return response.Headers.TryGetValues(name, out var values) &&
               int.TryParse(values.FirstOrDefault(), NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            ? number
            : null;
    }

    private void NotifyRateLimit(HttpResponseMessage response, TimeSpan? retryAfter)
    {
        var rateLimit = GetHeaderNumber(response, "X-RateLimit-Limit");
        var rateRemaining = GetHeaderNumber(response, "X-RateLimit-Remaining");
        if (!rateLimit.HasValue || !rateRemaining.HasValue)
            return;

        RateChanged?.Invoke(this, new AniRateEventArgs
        (
            rateLimit.Value,
            rateRemaining.Value,
            retryAfter.HasValue ? (int)Math.Ceiling(retryAfter.Value.TotalSeconds) : null,
            GetHeaderNumber(response, "X-RateLimit-Reset")
        ));
    }

    private static AniPagination<TObject> ParsePagination<TObject>(JToken? connection, string field)
    {
        var container = connection as JObject;
        return new AniPagination<TObject>(
            GqlParser.ParseFromJson<PageInfo?>(container?["pageInfo"]) ?? new PageInfo(),
            GqlParser.ParseFromJson<TObject[]?>(container?[field]) ?? Array.Empty<TObject>()
        );
    }
}
