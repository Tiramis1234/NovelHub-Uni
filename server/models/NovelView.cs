namespace server.models
{
    /// <summary>One counted view of a novel by one viewer on one (UTC) day.</summary>
    public class NovelView
    {
        public int Id { get; set; }
        public int NovelId { get; set; }
        /// <summary>"u:{userId}" for signed-in users, "a:{browserId}" for anonymous ones.</summary>
        public string ViewerKey { get; set; } = string.Empty;
        public DateOnly Date { get; set; }

        public Novel? Novel { get; set; }
    }
}
