using System.Net;
using AniListNet.Objects;
using static AniListNet.Tests.FakeHandler;

namespace AniListNet.Tests;

public class ResponseTests
{
    [Fact]
    public async Task ParsesMedia()
    {
        using var client = new AniClient(new FakeHandler(Respond("""
            {"data":{"Media":{
                "id":1,"title":{"romaji":"Cowboy Bebop"},"type":"ANIME","format":"TV","status":"FINISHED",
                "description":"Text","descriptionHtml":"<p>Text</p>","startDate":{"year":1998,"month":4,"day":3},
                "duration":24,"updatedAt":1700000000,"coverImage":{"large":"https://example.com/a.png","color":"#f1785d"},
                "genres":["Action"],"isFavourite":true,"synonyms":["2026-01-02T03:04:05"],
                "mediaListEntry":{"id":2,"status":"CURRENT","score":8.5,"media":{"episodes":26}}
            }}}
            """)));

        var media = await client.GetMediaAsync(1);

        Assert.Equal("Cowboy Bebop", media.Title.RomajiTitle);
        Assert.Equal(MediaFormat.TV, media.Format);
        Assert.Equal("<p>Text</p>", media.DescriptionHtml);
        Assert.Equal(new DateTime(1998, 4, 3), media.StartDate.ToDateTime());
        Assert.Equal(TimeSpan.FromMinutes(24), media.Duration);
        Assert.Equal(new DateTime(2023, 11, 14, 22, 13, 20), media.UpdatedAt);
        Assert.Equal("https://example.com/a.png", media.Cover.LargeImageUrl.AbsoluteUri);
        Assert.Equal(0xF1, media.Cover.Color.R);
        Assert.Equal(["2026-01-02T03:04:05"], media.Synonyms);
        Assert.Equal(26, media.Entry?.MaxProgress);
        Assert.True(media.IsFavorite);
    }

    [Fact]
    public async Task ParsesPage()
    {
        using var client = new AniClient(new FakeHandler(Respond("""
            {"data":{"Media":{"characters":{
                "pageInfo":{"total":5000,"perPage":1,"currentPage":2,"lastPage":3,"hasNextPage":true},
                "edges":[{"id":7,"role":"MAIN","node":{"id":8,"name":{"full":"Spike","alternativeSpoiler":["S"]}}}]
            }}}}
            """)));

        var page = await client.GetMediaCharactersAsync(1);

        Assert.True(page.HasNextPage);
        Assert.Equal(2, page.CurrentPageIndex);
        var edge = Assert.Single(page.Data);
        Assert.Equal(CharacterRole.Main, edge.Role);
        Assert.Equal("Spike", edge.Character.Name.FullName);
        Assert.Equal(["S"], edge.Character.Name.AlternativeSpoilerNames);
    }

    [Fact]
    public async Task AcceptsNullFields()
    {
        using var client = new AniClient(new FakeHandler(Respond("""
            {"data":{"Page":{
                "pageInfo":{"total":null,"hasNextPage":false},
                "mediaTrends":[{"mediaId":1,"date":1700000000,"averageScore":null,"popularity":null,"media":null}]
            }}}
            """)));

        var page = await client.GetTrendingMediaAsync();

        Assert.Equal(0, page.TotalCount);
        Assert.Equal(0, page.Data.Single().AverageScore);
        Assert.Equal(new DateTime(2023, 11, 14, 22, 13, 20), page.Data.Single().Date);
    }

    [Fact]
    public async Task AcceptsNullConnections()
    {
        using var client = new AniClient(new FakeHandler(Respond("""{"data":{"Media":{"staff":null}}}""")));

        Assert.Empty((await client.GetMediaStaffAsync(1)).Data);
    }

    [Fact]
    public async Task ReportsListKind()
    {
        using var client = new AniClient(new FakeHandler(Respond(
            """{"data":{"MediaListCollection":{"lists":[{"name":"Best","isCustomList":true}]}}}""")));

        var list = (await client.GetUserListCollectionAsync(1, MediaType.Anime)).Lists.Single();

        Assert.True(list.IsCustomList);
#pragma warning disable CS0618
        Assert.Equal("True", list.IsCustom);
#pragma warning restore CS0618
    }

    [Theory]
    [InlineData("""{"data":null,"errors":[{"message":"Not Found.","status":404}]}""", HttpStatusCode.NotFound, "Not Found.")]
    [InlineData("""{"data":{"Media":null},"errors":[{"message":"Internal"}]}""", HttpStatusCode.OK, "Internal")]
    [InlineData("""{"data":null}""", HttpStatusCode.OK, "status code 200")]
    [InlineData("""{"error":"Down"}""", HttpStatusCode.Forbidden, "status code 403")]
    [InlineData("<html>Bad gateway</html>", HttpStatusCode.BadGateway, "status code 502")]
    [InlineData("", HttpStatusCode.ServiceUnavailable, "status code 503")]
    public async Task ThrowsOnFailure(string body, HttpStatusCode status, string message)
    {
        using var client = new AniClient(new FakeHandler(Respond(body, status)));

        var exception = await Assert.ThrowsAsync<AniException>(() => client.GetMediaAsync(1));

        Assert.Contains(message, exception.Message);
        Assert.Equal(status, exception.StatusCode);
        Assert.Equal(body, exception.ActualResponseBody);
        Assert.StartsWith("{Media(id:1){", exception.ActualRequestBody);
        Assert.Null(exception.RetryAfter);
    }

    [Fact]
    public async Task KeepsPartialData()
    {
        using var client = new AniClient(new FakeHandler(Respond(
            """{"data":{"Media":{"id":1,"title":null}},"errors":[{"message":"Internal"}]}""")));

        Assert.Equal(1, (await client.GetMediaAsync(1)).Id);
    }
}
