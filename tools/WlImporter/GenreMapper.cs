namespace WlImporter;

/// <summary>Maps Wolne Lektury genres onto the small, normalized genre set used by NovelHub.</summary>
public static class GenreMapper
{
    private static readonly Dictionary<string, string[]> Map = new(StringComparer.OrdinalIgnoreCase)
    {
        ["powieść"] = new[] { "Powieść" },
        ["powieść historyczna"] = new[] { "Powieść", "Historyczna" },
        ["powieść dla dzieci i młodzieży"] = new[] { "Powieść", "Młodzieżowa" },
        ["powieść przygodowa"] = new[] { "Powieść", "Przygodowa" },
        ["powieść kryminalna"] = new[] { "Powieść", "Kryminalna" },
        ["nowela"] = new[] { "Nowela" },
        ["opowiadanie"] = new[] { "Nowela" },
    };

    public static IReadOnlyList<string> Normalize(IEnumerable<string> wlGenres, bool translated, IEnumerable<string> extra)
    {
        var result = new List<string>();
        foreach (var genre in wlGenres)
        {
            if (Map.TryGetValue(genre.Trim(), out var mapped))
            {
                result.AddRange(mapped);
            }
            else
            {
                Console.Error.WriteLine($"  ! unknown genre '{genre}', skipped (add it to GenreMapper)");
            }
        }

        result.Add(translated ? "Literatura obca" : "Literatura polska");
        result.AddRange(extra);
        return result.Distinct().OrderBy(g => g, StringComparer.Create(new System.Globalization.CultureInfo("pl-PL"), false)).ToList();
    }
}
