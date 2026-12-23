using AniListNet.Helpers;

namespace AniListNet.Objects;

public class MediaList
{
    [GqlSelection("name")] public string Name { get; private set; }
    [GqlSelection("isCustomList")] public bool IsCustomList { get; private set; }
    [GqlSelection("status")] public MediaEntryStatus? Status { get; private set; }

    [Obsolete("Use IsCustomList instead.")]
    public string IsCustom => IsCustomList.ToString();
}
