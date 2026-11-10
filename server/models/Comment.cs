namespace server.models
{
    public class Comment
    {
        public int Id { get; set; }
        public int NovelId { get; set; }
        /// <summary>Null for comments on the novel page, set for comments under a chapter.</summary>
        public int? ChapterId { get; set; }
        public int UserId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? EditedAt { get; set; }
        public bool IsDeleted { get; set; }

        /// <summary>Root comment of the thread. Threads are one level deep.</summary>
        public int? ParentCommentId { get; set; }
        /// <summary>User mentioned when replying to a reply (shown as @username).</summary>
        public int? ReplyToUserId { get; set; }

        /// <summary>Not used by the application (image upload is out of scope).</summary>
        public string? ImageUrl { get; set; }

        public Novel? Novel { get; set; }
        public Chapter? Chapter { get; set; }
        public User? User { get; set; }
        public User? ReplyToUser { get; set; }
        public Comment? ParentComment { get; set; }
        public List<Comment> Replies { get; set; } = new();
    }
}
