using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace AniListNet.Helpers;

internal static class GqlParser
{
    private static readonly JsonSerializer JsonSerializer = new()
    {
        ContractResolver = new GqlObjectResolver(),
        NullValueHandling = NullValueHandling.Ignore // Most fields are nullable, but many properties are not
    };

    public static IList<GqlSelection> ParseToSelections<TObject>()
    {
        return ParseToSelections(typeof(TObject));
    }

    public static IList<GqlSelection> ParseToSelections(Type type)
    {
        var elementType = type.GetElementType();
        if (elementType is not null)
            type = elementType;
        var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        var properties = type.GetProperties(flags).Cast<MemberInfo>();
        var fields = type.GetFields(flags).Cast<MemberInfo>();
        var variables = properties.Concat(fields);
        var selections = new List<GqlSelection>();
        foreach (var variable in variables)
        {
            var selectionAttribute = variable.GetCustomAttribute<GqlSelectionAttribute>();
            if (selectionAttribute is null)
                continue;
            var subSelections = ParseToSelections(variable.MemberType switch
            {
                MemberTypes.Field => ((FieldInfo)variable).FieldType,
                MemberTypes.Property => ((PropertyInfo)variable).PropertyType,
                _ => throw new NotSupportedException()
            });
            var parameters = variable.GetCustomAttributes<GqlParameterAttribute>()
                .Select(attribute => new GqlParameter(attribute));
            var selection = new GqlSelection(selectionAttribute)
            {
                Parameters = parameters.ToList(),
                Selections = subSelections
            };
            if (!string.IsNullOrEmpty(selectionAttribute.Alias))
                selection.Alias = selectionAttribute.Alias;
            selections.Add(selection);
        }

        return selections;
    }

    public static string ParseToString(GqlSelection selection)
    {
        return ParseToString(new[] { selection });
    }

    public static string ParseToString(IEnumerable<GqlSelection> selections)
    {
        var stringBuilder = new StringBuilder();
        stringBuilder.Append('{');
        stringBuilder.Append(BuildSelections(selections));
        stringBuilder.Append('}');
        return stringBuilder.ToString();
    }

    /// <summary>
    /// Returns the response body as JSON, or null when it is not a JSON object, such as an error page from a proxy.
    /// </summary>
    public static JObject? ParseResponse(string text)
    {
        // Keep text that looks like a date as it is.
        using var reader = new JsonTextReader(new StringReader(text)) { DateParseHandling = DateParseHandling.None };
        try
        {
            return JObject.Load(reader);
        }
        catch (JsonReaderException)
        {
            return null;
        }
    }

    public static TObject ParseFromJson<TObject>(JToken? token)
    {
        return token is null || token.Type == JTokenType.Null ? default! : token.ToObject<TObject>(JsonSerializer)!;
    }

    private static string BuildSelections(IEnumerable<GqlSelection> selections)
    {
        var stringBuilder = new StringBuilder();
        foreach (var selection in selections)
        {
            stringBuilder.Append(stringBuilder.Length > 0 ? ',' : string.Empty);
            if (!string.IsNullOrEmpty(selection.Alias))
                stringBuilder.Append(selection.Alias + ":");
            stringBuilder.Append(selection.Name);
            if (selection.Parameters is { Count: > 0 })
                stringBuilder.Append($"({BuildParameters(selection.Parameters)})");
            if (selection.Selections is { Count: > 0 })
                stringBuilder.Append($"{{{BuildSelections(selection.Selections)}}}");
        }

        return stringBuilder.ToString();
    }

    private static string BuildParameters(IEnumerable<GqlParameter> parameters)
    {
        return string.Join(",", parameters.Select(parameter => $"{parameter.Name}:{BuildValue(parameter.Value)}"));
    }

    private static string BuildValue(object? value)
    {
        return value switch
        {
            null => "null",
            GqlLiteral literal => literal.Value,
            string text => JsonConvert.ToString(text), // GraphQL strings use the same escapes as JSON
            bool boolean => boolean ? "true" : "false",
            Enum member => HelperUtilities.GetEnumMemberValue(member),
            IEnumerable<GqlParameter> parameters => $"{{{BuildParameters(parameters)}}}",
            IEnumerable items => $"[{string.Join(",", items.Cast<object?>().Select(BuildValue))}]",
            IFormattable number => number.ToString(null, CultureInfo.InvariantCulture),
            _ => throw new ArgumentException($"Unsupported value type {value.GetType()}.", nameof(value))
        };
    }
}
