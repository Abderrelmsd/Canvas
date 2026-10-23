namespace Canvas;

/// <summary>Meaning of a badge or alert; decides its colours.</summary>
public enum Tone { Neutral, Info, Positive, Negative, Ai }

public enum ButtonVariant { Primary, Secondary, Ghost }

/// <summary>A field of a <see cref="Components.DynamicForm"/>.</summary>
/// <param name="Type">Text, Number, Decimal, Date, YesNo or Choice.</param>
public sealed record FormField(string Key, string Type, IReadOnlyDictionary<string, string> Labels)
{
    public bool Required { get; init; }
    public IReadOnlyList<string> Choices { get; init; } = [];
    public int SortOrder { get; init; }
    public bool Hidden { get; init; }
    public bool ReadOnly { get; init; }
    public string? Hint { get; init; }

    public string Label(string culture) =>
        Labels.TryGetValue(culture, out var l) ? l
        : Labels.TryGetValue(culture.Split('-')[0], out l) ? l
        : Labels.Values.FirstOrDefault() ?? Key;
}
