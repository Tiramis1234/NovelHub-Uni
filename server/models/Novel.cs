namespace server.models
{
    public enum NovelStatus
    {
        Ongoing = 0,
        Completed = 1,
        Hiatus = 2
    }

    public class Novel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public NovelStatus Status { get; set; } = NovelStatus.Ongoing;

        public string? CoverUrl { get; set; }
        public string? CoverAttribution { get; set; }
        public string? SourceUrl { get; set; }
        public string? License { get; set; }

        public DateTime CreatedAt { get; set; }
        /// <summary>Time of the most recently published chapter.</summary>
        public DateTime UpdatedAt { get; set; }

        public int ViewCount { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public List<Chapter> Chapters { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
        public List<Genre> Genres { get; set; } = new();
        public List<Rating> Ratings { get; set; } = new();
    }
}
