using Microsoft.EntityFrameworkCore;
using server.models;

namespace server.data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<Novel> Novels => Set<Novel>();
        public DbSet<Chapter> Chapters => Set<Chapter>();
        public DbSet<Genre> Genres => Set<Genre>();
        public DbSet<Bookmark> Bookmarks => Set<Bookmark>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<Rating> Ratings => Set<Rating>();
        public DbSet<NovelView> NovelViews => Set<NovelView>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.Username).HasMaxLength(20);
                e.Property(u => u.NormalizedUsername).HasMaxLength(20);
                e.Property(u => u.Email).HasMaxLength(254);
                e.HasIndex(u => u.NormalizedUsername).IsUnique();
                e.HasIndex(u => u.Email).IsUnique();
            });

            modelBuilder.Entity<Novel>(e =>
            {
                e.Property(n => n.Title).HasMaxLength(200);
                e.Property(n => n.Slug).HasMaxLength(120);
                e.Property(n => n.Author).HasMaxLength(200);
                e.HasIndex(n => n.Slug).IsUnique();
                e.HasIndex(n => n.UpdatedAt);
                e.HasOne(n => n.User).WithMany(u => u.Novels).HasForeignKey(n => n.UserId);
                e.HasMany(n => n.Genres).WithMany(g => g.Novels).UsingEntity("NovelGenres");
            });

            modelBuilder.Entity<Genre>(e =>
            {
                e.Property(g => g.Name).HasMaxLength(60);
                e.Property(g => g.Slug).HasMaxLength(60);
                e.HasIndex(g => g.Slug).IsUnique();
            });

            modelBuilder.Entity<Chapter>(e =>
            {
                e.HasIndex(c => new { c.NovelId, c.ChapterNumber }).IsUnique();
                e.HasOne(c => c.Novel).WithMany(n => n.Chapters).HasForeignKey(c => c.NovelId);
            });

            modelBuilder.Entity<Bookmark>(e =>
            {
                e.HasIndex(b => new { b.UserId, b.NovelId }).IsUnique();
                e.HasOne(b => b.User).WithMany(u => u.Bookmarks).HasForeignKey(b => b.UserId);
                e.HasOne(b => b.Novel).WithMany().HasForeignKey(b => b.NovelId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(b => b.LastChapterRead).WithMany().HasForeignKey(b => b.LastChapterReadId).OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Comment>(e =>
            {
                e.HasIndex(c => new { c.NovelId, c.ChapterId, c.CreatedAt });
                e.HasOne(c => c.Novel).WithMany(n => n.Comments).HasForeignKey(c => c.NovelId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(c => c.Chapter).WithMany().HasForeignKey(c => c.ChapterId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(c => c.User).WithMany(u => u.Comments).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(c => c.ReplyToUser).WithMany().HasForeignKey(c => c.ReplyToUserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(c => c.ParentComment).WithMany(c => c.Replies).HasForeignKey(c => c.ParentCommentId).OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<Rating>(e =>
            {
                e.HasIndex(r => new { r.UserId, r.NovelId }).IsUnique();
                e.ToTable(t => t.HasCheckConstraint("CK_Ratings_Value", "[Value] BETWEEN 1 AND 5"));
                e.HasOne(r => r.User).WithMany(u => u.Ratings).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.NoAction);
                e.HasOne(r => r.Novel).WithMany(n => n.Ratings).HasForeignKey(r => r.NovelId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<NovelView>(e =>
            {
                e.Property(v => v.ViewerKey).HasMaxLength(70);
                e.HasIndex(v => new { v.NovelId, v.ViewerKey, v.Date }).IsUnique();
                e.HasIndex(v => new { v.Date, v.NovelId });
                e.HasOne(v => v.Novel).WithMany().HasForeignKey(v => v.NovelId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
