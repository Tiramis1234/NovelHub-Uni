namespace server.models
{
    /// <summary>
    /// Reading state of a user for a novel: library membership and reading progress.
    /// One row per (user, novel).
    /// </summary>
    public class Bookmark
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int NovelId { get; set; }

        public bool IsInLibrary { get; set; }
        public DateTime? BookmarkedAt { get; set; }

        public int? LastChapterReadId { get; set; }
        public DateTime UpdatedAt { get; set; }

        public User? User { get; set; }
        public Novel? Novel { get; set; }
        public Chapter? LastChapterRead { get; set; }
    }
}
