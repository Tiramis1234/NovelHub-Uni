namespace server.models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string NormalizedUsername { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? ProfileImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }

        /// <summary>System accounts (e.g. the Wolne Lektury importer) own content but can never log in.</summary>
        public bool IsSystem { get; set; }

        public int FailedLoginAttempts { get; set; }
        public DateTime? LockoutEnd { get; set; }

        public List<Novel> Novels { get; set; } = new();
        public List<Bookmark> Bookmarks { get; set; } = new();
        public List<Comment> Comments { get; set; } = new();
        public List<Rating> Ratings { get; set; } = new();
    }
}
