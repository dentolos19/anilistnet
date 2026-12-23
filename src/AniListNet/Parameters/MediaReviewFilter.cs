using AniListNet.Helpers;
using AniListNet.Objects;

namespace AniListNet.Parameters;

public class MediaReviewFilter
{
    public MediaType? Type { get; set; }
    public MediaReviewSort Sort { get; set; } = MediaReviewSort.Rating;
    public bool SortDescending { get; set; } = true;

    internal IList<GqlParameter> ToParameters()
    {
        var parameters = new List<GqlParameter>
        {
            new("sort", HelperUtilities.GetSortLiteral(Sort, SortDescending))
        };
        if (Type.HasValue)
            parameters.Add(new GqlParameter("mediaType", Type.Value));
        return parameters;
    }
}
