using System.IO.Compression;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml.Linq;
using WlImporter;

// Downloads selected books from the Wolne Lektury public API and writes NovelHub seed data:
//   <out>/novels.json.gz   metadata + chapters
//   <out>/covers/<slug>.jpg
// Usage: dotnet run --project tools/WlImporter -- [--books tools/WlImporter/books.txt] [--out server/SeedData]

var booksFile = ArgValue("--books") ?? Path.Combine("tools", "WlImporter", "books.txt");
var outDir = ArgValue("--out") ?? Path.Combine("server", "SeedData");
var coversDir = Path.Combine(outDir, "covers");
Directory.CreateDirectory(coversDir);

using var http = new HttpClient { BaseAddress = new Uri("https://wolnelektury.pl/"), Timeout = TimeSpan.FromMinutes(2) };
http.DefaultRequestHeaders.UserAgent.ParseAdd("NovelHub-WlImporter/1.0 (student project)");

var entries = File.ReadAllLines(booksFile)
    .Select(l => l.Trim())
    .Where(l => l.Length > 0 && !l.StartsWith('#'))
    .Select(l =>
    {
        var parts = l.Split('|', 2, StringSplitOptions.TrimEntries);
        var extra = parts.Length > 1
            ? parts[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            : Array.Empty<string>();
        return (Slug: parts[0], Extra: extra);
    })
    .ToList();

var novels = new List<SeedNovel>();
foreach (var (slug, extra) in entries)
{
    Console.WriteLine($"→ {slug}");
    var meta = await GetJson<WlBook>($"api/books/{slug}/");
    var xml = XDocument.Parse(await http.GetStringAsync($"media/book/xml/{slug}.xml"));
    var parsed = WlXmlParser.Parse(xml, meta.Title);

    string? coverFile = null;
    if (!string.IsNullOrEmpty(meta.Cover))
    {
        coverFile = $"{slug}.jpg";
        await File.WriteAllBytesAsync(Path.Combine(coversDir, coverFile), await http.GetByteArrayAsync(meta.Cover));
    }

    var genres = GenreMapper.Normalize(meta.Genres.Select(g => g.Name), meta.Translators.Count > 0, extra);
    novels.Add(new SeedNovel(
        WlSlug: slug,
        Title: WlXmlParser.Clean(meta.Title),
        Author: string.Join(", ", meta.Authors.Select(a => a.Name)),
        Translators: meta.Translators.Select(t => t.Name).ToList(),
        Description: parsed.Description,
        Genres: genres,
        SourceUrl: meta.Url,
        License: parsed.License,
        CoverFile: coverFile,
        CoverAttribution: parsed.CoverAttribution,
        Chapters: parsed.Chapters.Select(c => new SeedChapter(c.Title, c.Content)).ToList()));

    Console.WriteLine($"  {parsed.Chapters.Count} chapters, {parsed.Chapters.Sum(c => c.Content.Length) / 1024} kB, genres: {string.Join(", ", genres)}");
    await Task.Delay(500); // be polite to the API
}

var output = Path.Combine(outDir, "novels.json.gz");
await using (var file = File.Create(output))
await using (var gzip = new GZipStream(file, CompressionLevel.SmallestSize))
{
    await JsonSerializer.SerializeAsync(gzip, new SeedFile("Wolne Lektury (https://wolnelektury.pl)", novels), JsonOptions());
}
Console.WriteLine($"Wrote {novels.Count} novels to {output} ({new FileInfo(output).Length / 1024} kB)");

string? ArgValue(string name)
{
    var index = Array.IndexOf(args, name);
    return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
}

async Task<T> GetJson<T>(string url) =>
    await JsonSerializer.DeserializeAsync<T>(await http.GetStreamAsync(url), JsonOptions())
    ?? throw new InvalidDataException($"Empty response from {url}");

static JsonSerializerOptions JsonOptions() => new()
{
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

internal sealed record WlPerson(string Name);
internal sealed record WlBook(string Title, string Url, List<WlPerson> Authors, List<WlPerson> Translators, List<WlPerson> Genres, string? Cover);

// Keep in sync with server/Seed/SeedFile.cs
internal sealed record SeedFile(string Source, List<SeedNovel> Novels);
internal sealed record SeedNovel(
    string WlSlug, string Title, string Author, List<string> Translators, string Description, IReadOnlyList<string> Genres,
    string SourceUrl, string? License, string? CoverFile, string? CoverAttribution, List<SeedChapter> Chapters);
internal sealed record SeedChapter(string Title, string Content);
