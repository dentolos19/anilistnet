using AniListNet.Helpers;

namespace AniListNet.Parameters;

public class UserListOptionsMutation
{
    public string[]? SectionOrder { get; set; }
    public bool? SplitCompletedSectionByFormat { get; set; }

    [Obsolete("AniList expects the names of the lists and rejects this value. Use CustomListNames instead.")]
    public bool? CustomLists { get; set; }

    public string[]? CustomListNames { get; set; }
    public string[]? AdvancedScoring { get; set; }
    public bool? IsAdvancedScoringEnabled { get; set; }
    public string? Theme { get; set; }

    internal IList<GqlParameter> ToParameters()
    {
        var parameters = new List<GqlParameter>();
        if (SectionOrder is { Length: > 0 })
            parameters.Add(new GqlParameter("sectionOrder", SectionOrder));
        if (SplitCompletedSectionByFormat.HasValue)
            parameters.Add(new GqlParameter("splitCompletedSectionByFormat", SplitCompletedSectionByFormat));
        if (CustomListNames is { Length: > 0 })
            parameters.Add(new GqlParameter("customLists", CustomListNames));
#pragma warning disable CS0618
        else if (CustomLists.HasValue)
            parameters.Add(new GqlParameter("customLists", CustomLists));
#pragma warning restore CS0618
        if (AdvancedScoring is { Length: > 0 })
            parameters.Add(new GqlParameter("advancedScoring", AdvancedScoring));
        if (IsAdvancedScoringEnabled.HasValue)
            parameters.Add(new GqlParameter("advancedScoringEnabled", IsAdvancedScoringEnabled));
        if (!string.IsNullOrEmpty(Theme))
            parameters.Add(new GqlParameter("theme", Theme));
        return parameters;
    }
}
