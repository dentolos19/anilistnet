using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;

namespace AniListNet.Tests;

/// <summary>
/// Records each request and answers with the given responses in order, so no test reaches the live API.
/// </summary>
internal sealed class FakeHandler(params HttpResponseMessage[] responses) : HttpMessageHandler
{
    private readonly Queue<HttpResponseMessage> _responses = new(responses);

    public List<string?> Authorizations { get; } = [];
    public List<string> Queries { get; } = [];

    public static HttpResponseMessage Respond(string body, HttpStatusCode status = HttpStatusCode.OK,
        params (string Name, string Value)[] headers)
    {
        var response = new HttpResponseMessage(status)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };
        foreach (var (name, value) in headers)
            response.Headers.Add(name, value);
        return response;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Authorizations.Add(request.Headers.Authorization?.ToString());
        var body = JObject.Parse(await request.Content!.ReadAsStringAsync(cancellationToken));
        Queries.Add(body.Value<string>("query")!);
        return _responses.Dequeue();
    }
}
