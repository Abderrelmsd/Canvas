using System.Collections.Concurrent;

namespace Canvas;

/// <summary>
/// Icons by name (24×24 stroked paths). Canvas ships the common ones; a product registers its own (module icons) at startup with
/// <see cref="Register"/>.
/// </summary>
public static class IconSet
{
    private static readonly ConcurrentDictionary<string, string[]> Icons = new(StringComparer.Ordinal)
    {
        ["alert"] = ["M12 4l9 15H3zM12 10v4M12 17v.5"],
        ["calendar"] = ["M4 6h16v14H4zM4 10h16M9 3v4M15 3v4"],
        ["check"] = ["M5 12.5l4.5 4.5L19 7"],
        ["chevron"] = ["M9 6l6 6-6 6"],
        ["close"] = ["M6 6l12 12M18 6 6 18"],
        ["document"] = ["M7 3h7l4 4v14H7zM14 3v4h4"],
        ["expand"] = ["M14 4h6v6M10 20H4v-6M20 4l-7 7M4 20l7-7"],
        ["home"] = ["M4 11 12 4l8 7v9H4z", "M10 20v-6h4v6"],
        ["inbox"] = ["M4 13 6.5 5h11L20 13v6H4z", "M4 13h5l1 2h4l1-2h5"],
        ["menu"] = ["M4 7h16M4 12h16M4 17h16"],
        ["page"] = ["M7 3h7l4 4v14H7zM14 3v4h4"],
        ["plus"] = ["M12 5v14M5 12h14"],
        ["search"] = ["M11 4.5a6.5 6.5 0 1 0 0 13 6.5 6.5 0 0 0 0-13", "m15.5 15.5 4 4"],
        ["send"] = ["M5 12h14M13 6l6 6-6 6"],
        ["settings"] = ["M4 7h3M11 7h9M4 17h9M17 17h3", "M9 5a2 2 0 1 0 0 4 2 2 0 0 0 0-4M15 15a2 2 0 1 0 0 4 2 2 0 0 0 0-4"],
        ["star"] = ["m12 3 2.7 5.6 6.1.9-4.4 4.3 1 6.1L12 17l-5.4 2.9 1-6.1-4.4-4.3 6.1-.9z"],
        ["user"] = ["M12 4.5a3.5 3.5 0 1 0 0 7 3.5 3.5 0 0 0 0-7M5 20c0-4 3-6 7-6s7 2 7 6"],
    };

    /// <summary>The fallback for an unknown name, so a typo shows a page icon instead of nothing.</summary>
    public const string Fallback = "page";

    public static IReadOnlyCollection<string> Names => Icons.Keys.ToList();

    public static bool Contains(string name) => Icons.ContainsKey(name);

    public static string[] Get(string name) => Icons.TryGetValue(name, out var paths) ? paths : Icons[Fallback];

    /// <summary>Adds or replaces an icon.</summary>
    public static void Register(string name, params string[] paths)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (paths.Length == 0) throw new ArgumentException("An icon has at least one path.", nameof(paths));
        Icons[name] = paths;
    }

    public static void Register(IReadOnlyDictionary<string, string[]> icons)
    {
        foreach (var (name, paths) in icons) Register(name, paths);
    }
}
