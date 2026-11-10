namespace server.models
{
    public class Chapter
    {
        public int Id { get; set; }
        public int ChapterNumber { get; set; }
        public string Title { get; set; } = string.Empty;
        /// <summary>Plain text; paragraphs are separated by a blank line.</summary>
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public int NovelId { get; set; }
        public Novel? Novel { get; set; }
    }
}
