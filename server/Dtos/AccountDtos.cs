namespace server.Dtos
{
    public sealed record RegisterRequest(string? Username, string? Email, string? Password);

    /// <param name="Login">Username or e-mail address.</param>
    public sealed record LoginRequest(string? Login, string? Password);

    public sealed record UserDto(int Id, string Username, string Email, DateTime CreatedAt);

    public sealed record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);

    public sealed record ProfileRatingDto(string NovelSlug, string NovelTitle, string? CoverUrl, int Value, DateTime UpdatedAt);

    public sealed record ProfileDto(
        string Username,
        DateTime CreatedAt,
        int LibraryCount,
        int CommentCount,
        IReadOnlyList<ProfileRatingDto> Ratings);
}
