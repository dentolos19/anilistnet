using System.Net;
using static AniListNet.Tests.FakeHandler;

namespace AniListNet.Tests;

public class ClientTests
{
    private const string Genres = """{"data":{"GenreCollection":["Action"]}}""";
    private const string InvalidToken = """{"data":null,"errors":[{"message":"Invalid token","status":400}]}""";
    private const string Viewer = """{"data":{"Viewer":{"id":1}}}""";

    [Fact]
    public async Task SendsTokenAfterAuthenticating()
    {
        var handler = new FakeHandler(Respond(Genres), Respond(Viewer), Respond(Genres));
        using var client = new AniClient(handler);

        await client.GetGenreCollectionAsync();
        Assert.True(await client.TryAuthenticateAsync("first"));
        await client.GetGenreCollectionAsync();

        Assert.True(client.IsAuthenticated);
        Assert.Equal([null, "Bearer first", "Bearer first"], handler.Authorizations);
    }

    [Theory]
    [InlineData(HttpStatusCode.BadRequest, InvalidToken)]
    [InlineData(HttpStatusCode.Unauthorized, """{"errors":[{"message":"Unauthorized.","status":401}]}""")]
    public async Task ClearsAuthenticationWhenTokenIsRejected(HttpStatusCode status, string body)
    {
        var handler = new FakeHandler(Respond(Viewer), Respond(body, status), Respond(Genres));
        using var client = new AniClient(handler);

        await client.TryAuthenticateAsync("first");
        Assert.False(await client.TryAuthenticateAsync("second"));
        await client.GetGenreCollectionAsync();

        Assert.False(client.IsAuthenticated);
        Assert.Null(handler.Authorizations[^1]);
    }

    [Fact]
    public async Task KeepsAuthenticationWhenTokenCannotBeChecked()
    {
        var handler = new FakeHandler(Respond(Viewer), Respond("", HttpStatusCode.BadGateway), Respond(Genres));
        using var client = new AniClient(handler);

        await client.TryAuthenticateAsync("first");
        var exception = await Assert.ThrowsAsync<AniException>(() => client.TryAuthenticateAsync("second"));
        await client.GetGenreCollectionAsync();

        Assert.DoesNotContain("second", exception.ToString());
        Assert.DoesNotContain("second", exception.ActualRequestBody);
        Assert.True(client.IsAuthenticated);
        Assert.Equal("Bearer first", handler.Authorizations[^1]);
    }

    [Fact]
    public async Task ReportsRateLimit()
    {
        using var client = new AniClient(new FakeHandler(Respond(Genres, HttpStatusCode.OK,
            ("X-RateLimit-Limit", "90"), ("X-RateLimit-Remaining", "59"))));
        AniRateEventArgs? rate = null;
        client.RateChanged += (_, args) => rate = args;

        await client.GetGenreCollectionAsync();

        Assert.Equal((90, 59, null, null), (rate!.RateLimit, rate.RateRemaining, rate.RetryAfter, rate.RateReset));
    }

    [Fact]
    public async Task ReportsRateLimitWhenLimited()
    {
        using var client = new AniClient(new FakeHandler(Respond(
            """{"data":null,"errors":[{"message":"Too Many Requests.","status":429}]}""", HttpStatusCode.TooManyRequests,
            ("Retry-After", "30"), ("X-RateLimit-Limit", "90"), ("X-RateLimit-Remaining", "0"),
            ("X-RateLimit-Reset", "1502035959"))));
        AniRateEventArgs? rate = null;
        client.RateChanged += (_, args) => rate = args;

        var exception = await Assert.ThrowsAsync<AniException>(() => client.GetGenreCollectionAsync());

        Assert.Equal(HttpStatusCode.TooManyRequests, exception.StatusCode);
        Assert.Equal(TimeSpan.FromSeconds(30), exception.RetryAfter);
        Assert.Equal((90, 0, 30), (rate!.RateLimit, rate.RateRemaining, rate.RetryAfter));
        Assert.Equal(new DateTime(2017, 8, 6, 16, 12, 39), rate.RateReset);
    }

    [Fact]
    public async Task CancelsRequest()
    {
        var handler = new FakeHandler(Respond(Genres));
        using var client = new AniClient(handler);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetGenreCollectionAsync(new CancellationToken(true)));

        Assert.Empty(handler.Queries);
    }
}
