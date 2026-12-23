using AniListNet.Helpers;
using AniListNet.Objects;

namespace AniListNet.Parameters;

public class SearchMediaFilter
{
    public MediaSeason? Season { get; set; }
    public int SeasonYear { get; set; } = DateTime.Now.Year;
    public MediaType? Type { get; set; }
    public bool? IsAdult { get; set; }
    public bool? OnList { get; set; }
    public string? Query { get; set; }
    public IDictionary<MediaFormat, bool> Format { get; set; } = new Dictionary<MediaFormat, bool>();
    public IDictionary<MediaStatus, bool> Status { get; set; } = new Dictionary<MediaStatus, bool>();
    public IDictionary<string, bool> Genres { get; set; } = new Dictionary<string, bool>();

    [Obsolete("AniList expects the names of the tags and rejects IDs. Use TagNames instead.")]
    public IDictionary<int, bool> Tags { get; set; } = new Dictionary<int, bool>();

    public IDictionary<string, bool> TagNames { get; set; } = new Dictionary<string, bool>();
    public MediaSort Sort { get; set; } = MediaSort.Relevance;
    public bool SortDescending { get; set; } = true;

    internal IList<GqlParameter> ToParameters()
    {
        var parameters = new List<GqlParameter>();
        if (Season.HasValue)
            parameters.AddRange(new GqlParameter[]
            {
                new("season", Season),
                new("seasonYear", SeasonYear)
            });
        if (Type.HasValue)
            parameters.Add(new GqlParameter("type", Type));
        if (IsAdult.HasValue)
            parameters.Add(new GqlParameter("isAdult", IsAdult));
        if (OnList.HasValue)
            parameters.Add(new GqlParameter("onList", OnList));
        if (!string.IsNullOrEmpty(Query))
            parameters.Add(new GqlParameter("search", Query));
        if (Format is { Count: > 0 })
        {
            var (includedItems, excludedItems) = Format.SeparateByBooleans();
            if (includedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("format_in", includedItems));
            if (excludedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("format_not_in", excludedItems));
        }

        if (Status is { Count: > 0 })
        {
            var (includedItems, excludedItems) = Status.SeparateByBooleans();
            if (includedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("status_in", includedItems));
            if (excludedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("status_not_in", excludedItems));
        }

        if (Genres is { Count: > 0 })
        {
            var (includedItems, excludedItems) = Genres.SeparateByBooleans();
            if (includedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("genre_in", includedItems));
            if (excludedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("genre_not_in", excludedItems));
        }

        if (TagNames is { Count: > 0 })
        {
            var (includedItems, excludedItems) = TagNames.SeparateByBooleans();
            if (includedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("tag_in", includedItems));
            if (excludedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("tag_not_in", excludedItems));
        }
#pragma warning disable CS0618
        else if (Tags is { Count: > 0 })
        {
            var (includedItems, excludedItems) = Tags.SeparateByBooleans();
            if (includedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("tag_in", includedItems));
            if (excludedItems is { Length: > 0 })
                parameters.Add(new GqlParameter("tag_not_in", excludedItems));
        }
#pragma warning restore CS0618

        parameters.Add(new GqlParameter("sort", HelperUtilities.GetSortLiteral(Sort, SortDescending)));
        return parameters;
    }
}
