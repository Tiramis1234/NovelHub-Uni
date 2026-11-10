using server.models;

namespace server.Dtos
{
    public sealed record GenreDto(string Slug, string Name);

    public sealed record GenreWithCountDto(string Slug, string Name, int NovelCount);

    public sealed record RatingSummaryDto(double? Average, int Count, int? MyRating);

    public sealed record ChapterRefDto(int Number, string Title);

    public sealed record NovelCardDto(
        int Id,
        string Slug,
        string Title,
        string Author,
        string Synopsis,
        string? CoverUrl,
        NovelStatus Status,
        IReadOnlyList<GenreDto> Genres,
        double? RatingAverage,
        int RatingCount,
        int ViewCount,
        int ChapterCount,
        DateTime UpdatedAt,
        ChapterRefDto? LatestChapter);

    public sealed record ChapterListItemDto(int Number, string Title, DateTime CreatedAt);

    public sealed record ReadingStateDto(bool InLibrary, int? LastChapterNumber);

    public sealed record NovelDetailsDto(
        int Id,
        string Slug,
        string Title,
        string Author,
        string Description,
        string? CoverUrl,
        string? CoverAttribution,
        string? SourceUrl,
        string? License,
        NovelStatus Status,
        IReadOnlyList<GenreDto> Genres,
        RatingSummaryDto Rating,
        int ViewCount,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        IReadOnlyList<ChapterListItemDto> Chapters,
        ReadingStateDto? Reading);

    public sealed record NovelSuggestionDto(string Slug, string Title, string Author, string? CoverUrl);

    public sealed record ChapterDto(
        int Number,
        string Title,
        string Content,
        string NovelSlug,
        string NovelTitle,
        int ChapterCount,
        int? PreviousNumber,
        int? NextNumber);
}
