using System.Reflection;
using System.Runtime.Serialization;

namespace AniListNet.Helpers;

internal static class HelperUtilities
{
    public static string GetEnumMemberValue(Enum @enum)
    {
        var field = @enum.GetType().GetField(@enum.ToString());
        var attribute = field?.GetCustomAttribute<EnumMemberAttribute>();
        return attribute?.Value ?? @enum.ToString();
    }

    public static GqlLiteral GetSortLiteral(Enum sort, bool descending)
    {
        // Sorting by search match has no descending variant.
        var value = GetEnumMemberValue(sort);
        return new GqlLiteral(descending && value != "SEARCH_MATCH" ? value + "_DESC" : value);
    }
}
