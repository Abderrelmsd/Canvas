using System.Text;
using System.Text.RegularExpressions;

namespace Canvas;

/// <summary>Builds token overrides, refusing anything that is not a known token with a plain value (no CSS injection).</summary>
public static partial class ThemeCss
{
    public static readonly IReadOnlySet<string> Tokens = new HashSet<string>(StringComparer.Ordinal)
    {
        "surface", "surface-raised", "ink", "ink-muted", "line", "brand", "brand-hover", "brand-tint", "on-brand", "accent", "accent-text", "accent-tint",
        "positive", "positive-tint", "negative", "negative-tint", "radius-sm", "radius-md", "radius-lg", "font-sans", "font-mono",
    };

    [GeneratedRegex(@"^(#[0-9a-fA-F]{3,8}|(rgb|rgba|hsl|hsla)\([0-9.,%\s/]+\)|[0-9.]+(px|rem|em)|[A-Za-z0-9 ,""'-]+)$")]
    private static partial Regex SafeValue();

    public static string? Build(IReadOnlyDictionary<string, string> light, IReadOnlyDictionary<string, string>? dark = null)
    {
        var css = new StringBuilder();
        Block(css, ":root", light);
        if (dark is { Count: > 0 })
        {
            Block(css, ":root[data-theme=\"dark\"]", dark);
            css.Append("@media (prefers-color-scheme: dark) {");
            Block(css, ":root:not([data-theme=\"light\"])", dark);
            css.Append('}');
        }

        return css.Length == 0 ? null : css.ToString();
    }

    private static void Block(StringBuilder css, string selector, IReadOnlyDictionary<string, string> tokens)
    {
        var lines = tokens.Where(t => Tokens.Contains(t.Key) && SafeValue().IsMatch(t.Value.Trim())).OrderBy(t => t.Key, StringComparer.Ordinal)
            .Select(t => $"--{t.Key}: {t.Value.Trim()};").ToList();
        if (lines.Count > 0) css.Append(selector).Append(" { ").AppendJoin(' ', lines).Append(" }");
    }
}
