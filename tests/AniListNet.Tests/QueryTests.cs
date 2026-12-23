using System.Globalization;
using AniListNet.Objects;
using AniListNet.Parameters;
using static AniListNet.Tests.FakeHandler;

namespace AniListNet.Tests;

public class QueryTests
{
    private const string EmptyPage = """{"data":{"Page":{"pageInfo":{},"media":[]}}}""";
    private const string SavedEntry = """{"data":{"SaveMediaListEntry":{"id":1}}}""";
    private const string SavedReview = """{"data":{"SaveReview":{"id":1}}}""";
    private const string UpdatedUser = """{"data":{"UpdateUser":{"id":1}}}""";

    [Theory]
    [InlineData("one piece", """search:"one piece",""")]
    [InlineData("""x"){id}injected:Viewer{id}#""", """search:"x\"){id}injected:Viewer{id}#",""")]
    [InlineData("""trailing\""", """search:"trailing\\",""")]
    [InlineData("$100", """search:"$100",""")]
    [InlineData("""$"x"){id}""", """search:"$\"x\"){id}",""")]
    public async Task EscapesSearchText(string text, string expected)
    {
        Assert.Contains(expected, await SearchAsync(new SearchMediaFilter { Query = text }));
    }

    [Fact]
    public async Task EscapesMultilineText()
    {
        var handler = new FakeHandler(Respond(SavedReview));
        using var client = new AniClient(handler);

        await client.SaveMediaReviewAsync(1, new MediaReviewMutation { Body = "  a\n\"\"\"){id}DeleteReview(id:1)" });

        Assert.Contains("""body:"  a\n\"\"\"){id}DeleteReview(id:1)")""", handler.Queries.Single());
    }

    [Fact]
    public async Task EscapesListItems()
    {
        var query = await SearchAsync(new SearchMediaFilter
        {
            Genres = new Dictionary<string, bool> { ["$Action"] = true, ["\"Drama"] = true, ["Horror"] = false },
            TagNames = new Dictionary<string, bool> { ["Space"] = true, ["Crime"] = false }
        });

        Assert.Contains("""genre_in:["$Action","\"Drama"],genre_not_in:["Horror"]""", query);
        Assert.Contains("""tag_in:["Space"],tag_not_in:["Crime"]""", query);
    }

    [Theory]
    [InlineData(MediaSort.Popularity, true, "sort:POPULARITY_DESC)")]
    [InlineData(MediaSort.Popularity, false, "sort:POPULARITY)")]
    [InlineData(MediaSort.Relevance, true, "sort:SEARCH_MATCH)")]
    public async Task WritesSortAsEnum(MediaSort sort, bool descending, string expected)
    {
        Assert.Contains(expected, await SearchAsync(new SearchMediaFilter { Sort = sort, SortDescending = descending }));
    }

    [Fact]
    public async Task WritesFilterValues()
    {
        var query = await SearchAsync(new SearchMediaFilter
        {
            Type = MediaType.Anime,
            IsAdult = false,
            Format = new Dictionary<MediaFormat, bool> { [MediaFormat.TV] = true, [MediaFormat.TVShort] = true }
        });

        Assert.StartsWith("{Page(page:2,perPage:5){pageInfo{", query);
        Assert.Contains("media(type:ANIME,isAdult:false,format_in:[TV,TV_SHORT],sort:SEARCH_MATCH){", query);
        Assert.Contains("descriptionHtml:description(asHtml:true)", query);
    }

    [Fact]
    public async Task WritesNumbersWithInvariantCulture()
    {
        var culture = CultureInfo.CurrentCulture;
        var handler = new FakeHandler(Respond(SavedEntry));
        using var client = new AniClient(handler);
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("de-DE");
            await client.SaveMediaEntryAsync(1, new MediaEntryMutation
            {
                Score = 7.5f,
                StartDate = new DateTime(2026, 1, 2)
            });
        }
        finally
        {
            CultureInfo.CurrentCulture = culture;
        }

        Assert.StartsWith(
            "mutation{SaveMediaListEntry(mediaId:1,score:7.5,startedAt:{year:2026,month:1,day:2}){",
            handler.Queries.Single());
    }

    [Fact]
    public async Task WritesCustomListNames()
    {
        var handler = new FakeHandler(Respond(UpdatedUser));
        using var client = new AniClient(handler);

        await client.UpdateUserOptionsAsync(new UserOptionsMutation
        {
            AnimeListOptions = new UserListOptionsMutation { CustomListNames = ["Best"] }
        });

        Assert.StartsWith("""mutation{UpdateUser(animeListOptions:{customLists:["Best"]}){""", handler.Queries.Single());
    }

    [Theory]
    [InlineData(MediaType.Anime, "animeId")]
    [InlineData(MediaType.Manga, "mangaId")]
    public async Task ReadsFavoriteAfterToggling(MediaType type, string field)
    {
        var handler = new FakeHandler(
            Respond("""{"data":{"ToggleFavourite":{"anime":{"pageInfo":{"total":1}}}}}"""),
            Respond("""{"data":{"Media":{"isFavourite":true}}}"""));
        using var client = new AniClient(handler);

        Assert.True(await client.ToggleMediaFavoriteAsync(1, type));
        Assert.Equal(
            [$"mutation{{ToggleFavourite({field}:1){{anime{{pageInfo{{total}}}}}}}}", "{Media(id:1){isFavourite}}"],
            handler.Queries);
    }

    private static async Task<string> SearchAsync(SearchMediaFilter filter)
    {
        var handler = new FakeHandler(Respond(EmptyPage));
        using var client = new AniClient(handler);
        await client.SearchMediaAsync(filter, new AniPaginationOptions(2, 5));
        return handler.Queries.Single();
    }
}
