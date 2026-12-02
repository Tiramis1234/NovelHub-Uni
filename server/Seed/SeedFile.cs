namespace server.Seed
{
    // Format produced by tools/WlImporter (keep in sync with tools/WlImporter/Program.cs).
    public sealed record SeedFile(string Source, List<SeedNovel> Novels);

    public sealed record SeedNovel(
        string WlSlug,
        string Title,
        string Author,
        List<string> Translators,
        string Description,
        List<string> Genres,
        string SourceUrl,
        string? License,
        string? CoverFile,
        string? CoverAttribution,
        List<SeedChapter> Chapters);

    public sealed record SeedChapter(string Title, string Content);
}
