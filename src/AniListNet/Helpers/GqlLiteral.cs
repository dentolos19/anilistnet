namespace AniListNet.Helpers;

/// <summary>
/// A value written to the query as is, such as an enum name. Never create one from caller input.
/// </summary>
internal class GqlLiteral
{
    public string Value { get; }

    public GqlLiteral(string value)
    {
        Value = value;
    }
}
