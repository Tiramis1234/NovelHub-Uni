using System.Text.RegularExpressions;

namespace server.Domain.Policies
{
    public static class RatingPolicy
    {
        public const int Min = 1;
        public const int Max = 5;

        public static string? Validate(int? value) =>
            value is null or < Min or > Max ? $"Ocena musi być liczbą całkowitą od {Min} do {Max}." : null;
    }

    public static class CommentPolicy
    {
        public const int MaxLength = 2000;
        public static readonly TimeSpan EditWindow = TimeSpan.FromMinutes(15);
        public const string DeletedPlaceholder = "[komentarz usunięty]";

        /// <summary>Trims the content and validates its length (1–2000 characters after trimming).</summary>
        public static string NormalizeContent(string? content)
        {
            var trimmed = content?.Trim() ?? string.Empty;
            if (trimmed.Length == 0)
                throw new ValidationException("content", "Komentarz nie może być pusty.");
            if (trimmed.Length > MaxLength)
                throw new ValidationException("content", $"Komentarz może mieć najwyżej {MaxLength} znaków.");
            return trimmed;
        }

        /// <summary>The author may edit for 15 minutes after posting (inclusive).</summary>
        public static bool IsWithinEditWindow(DateTime createdAt, DateTime now) => now - createdAt <= EditWindow;
    }

    public static class ReadingProgressRule
    {
        /// <summary>Progress only moves forward: re-reading an earlier chapter keeps the furthest one.</summary>
        public static bool ShouldAdvance(int? currentChapterNumber, int openedChapterNumber) =>
            currentChapterNumber is null || openedChapterNumber > currentChapterNumber;
    }

    /// <summary>A view is counted at most once per viewer, per novel, per UTC day.</summary>
    public static partial class ViewerKeyPolicy
    {
        /// <summary>Viewer key for the request, or null when the viewer cannot be identified.</summary>
        public static string? Resolve(int? userId, string? browserId)
        {
            if (userId is { } id)
                return $"u:{id}";
            if (browserId is not null && BrowserId().IsMatch(browserId))
                return $"a:{browserId}";
            return null;
        }

        [GeneratedRegex("^[A-Za-z0-9-]{8,64}$")]
        private static partial Regex BrowserId();
    }
}
