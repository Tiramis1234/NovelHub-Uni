namespace server.Dtos
{
    public sealed record RatingRequest(int? Value);

    public sealed record ViewResultDto(bool Counted, int ViewCount);

    public sealed record ProgressRequest(int? ChapterNumber);

    public sealed record LibraryItemDto(
        string Slug,
        string Title,
        string Author,
        string? CoverUrl,
        int ChapterCount,
        int? LastChapterNumber,
        string? LastChapterTitle,
        DateTime? BookmarkedAt,
        DateTime UpdatedAt);

    public sealed record CommentAuthorDto(int Id, string Username);

    public sealed record CommentDto(
        int Id,
        string Content,
        CommentAuthorDto? Author,
        string? ReplyToUsername,
        DateTime CreatedAt,
        DateTime? EditedAt,
        bool IsDeleted,
        bool CanEdit,
        bool CanDelete,
        IReadOnlyList<CommentDto> Replies);

    /// <param name="ParentId">Comment being replied to (a root comment or a reply).</param>
    /// <param name="ChapterNumber">Set to comment under a chapter instead of the novel page.</param>
    public sealed record CreateCommentRequest(string? Content, int? ParentId, int? ChapterNumber);

    public sealed record EditCommentRequest(string? Content);
}
