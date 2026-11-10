using System.IO.Compression;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain.Policies;
using server.models;

namespace server.Seed
{
    /// <summary>
    /// Fills an empty database with novels imported from Wolne Lektury plus demo accounts and activity.
    /// Runs only in Development and only when there are no novels yet; existing data is never touched.
    /// </summary>
    public sealed class DbSeeder
    {
        public static readonly IReadOnlyList<(string Username, string Email, string Password)> DemoAccounts = new[]
        {
            ("demo", "demo@novelhub.local", "Demo1234"),
            ("czytelniczka", "czytelniczka@novelhub.local", "Czytam2024"),
            ("krytyk", "krytyk@novelhub.local", "Krytyk123"),
        };

        public const string SystemUsername = "WolneLektury";

        private readonly ApplicationDBContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly TimeProvider _time;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<DbSeeder> _logger;

        public DbSeeder(ApplicationDBContext db, IPasswordHasher<User> hasher, TimeProvider time, IWebHostEnvironment env, ILogger<DbSeeder> logger)
        {
            _db = db;
            _hasher = hasher;
            _time = time;
            _env = env;
            _logger = logger;
        }

        public async Task SeedAsync(CancellationToken ct = default)
        {
            var seedDir = Path.Combine(AppContext.BaseDirectory, "SeedData");
            var seedPath = Path.Combine(seedDir, "novels.json.gz");
            if (!File.Exists(seedPath))
            {
                _logger.LogWarning("Seed skipped: {Path} not found. Run tools/WlImporter first.", seedPath);
                return;
            }

            if (await _db.Novels.AnyAsync(ct))
            {
                await RestoreMissingCoversAsync(seedDir, ct);
                _logger.LogInformation("Seed skipped: database already contains novels.");
                return;
            }

            SeedFile seed;
            await using (var stream = new GZipStream(File.OpenRead(seedPath), CompressionMode.Decompress))
            {
                seed = await JsonSerializer.DeserializeAsync<SeedFile>(stream, new JsonSerializerOptions(JsonSerializerDefaults.Web), ct)
                    ?? throw new InvalidDataException("Empty seed file.");
            }

            var now = _time.GetUtcNow().UtcDateTime;
            var random = new Random(2024);

            var system = NewUser(SystemUsername, "system@novelhub.local", now.AddDays(-365));
            system.IsSystem = true;
            _db.Users.Add(system);

            var demoUsers = DemoAccounts.Select((a, i) =>
            {
                var user = NewUser(a.Username, a.Email, now.AddDays(-90 + i * 10));
                user.PasswordHash = _hasher.HashPassword(user, a.Password);
                return user;
            }).ToList();
            _db.Users.AddRange(demoUsers);

            var genres = seed.Novels.SelectMany(n => n.Genres).Distinct()
                .ToDictionary(name => name, name => new Genre { Name = name, Slug = SlugGenerator.Generate(name) });
            _db.Genres.AddRange(genres.Values);

            var coversTarget = CoversDirectory();

            var takenSlugs = new HashSet<string>();
            var novels = new List<Novel>();
            foreach (var item in seed.Novels)
            {
                var slug = SlugGenerator.MakeUnique(SlugGenerator.Generate(item.Title), takenSlugs);
                takenSlugs.Add(slug);

                var createdAt = now.AddDays(-random.Next(60, 240)).AddMinutes(-random.Next(0, 1440));
                var updatedAt = now.AddHours(-random.Next(1, 24 * 21));

                string? coverUrl = null;
                if (item.CoverFile is not null && File.Exists(Path.Combine(seedDir, "covers", item.CoverFile)))
                {
                    File.Copy(Path.Combine(seedDir, "covers", item.CoverFile), Path.Combine(coversTarget, item.CoverFile), overwrite: true);
                    coverUrl = $"/covers/{item.CoverFile}";
                }

                var author = item.Translators.Count > 0 && item.Translators.All(t => !t.Contains("nieznany"))
                    ? $"{item.Author} (tłum. {string.Join(", ", item.Translators)})"
                    : item.Author;

                var novel = new Novel
                {
                    Title = item.Title,
                    Slug = slug,
                    Author = author,
                    Description = item.Description,
                    Status = NovelStatus.Completed,
                    CoverUrl = coverUrl,
                    CoverAttribution = item.CoverAttribution,
                    SourceUrl = item.SourceUrl,
                    License = item.License,
                    CreatedAt = createdAt,
                    UpdatedAt = updatedAt,
                    User = system,
                    Genres = item.Genres.Select(g => genres[g]).ToList(),
                };

                var count = item.Chapters.Count;
                novel.Chapters = item.Chapters.Select((c, i) => new Chapter
                {
                    ChapterNumber = i + 1,
                    Title = c.Title,
                    Content = c.Content,
                    // Chapters are spread evenly between the novel's creation and its last update.
                    CreatedAt = count == 1 ? updatedAt : createdAt + (updatedAt - createdAt) * i / (count - 1),
                }).ToList();

                novels.Add(novel);
            }

            _db.Novels.AddRange(novels);
            await _db.SaveChangesAsync(ct);

            SeedActivity(novels, demoUsers, now, random);
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Seeded {Novels} novels, {Chapters} chapters and {Users} demo accounts.",
                novels.Count, novels.Sum(n => n.Chapters.Count), demoUsers.Count);
        }

        private string CoversDirectory()
        {
            var path = Path.Combine(_env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot"), "covers");
            Directory.CreateDirectory(path);
            return path;
        }

        /// <summary>Copies seed covers that are referenced by novels but missing on disk (e.g. a fresh wwwroot volume).</summary>
        private async Task RestoreMissingCoversAsync(string seedDir, CancellationToken ct)
        {
            var sourceDir = Path.Combine(seedDir, "covers");
            if (!Directory.Exists(sourceDir)) return;

            var target = CoversDirectory();
            var covers = await _db.Novels.Where(n => n.CoverUrl != null).Select(n => n.CoverUrl!).ToListAsync(ct);
            var restored = 0;
            foreach (var url in covers)
            {
                var name = Path.GetFileName(url);
                var source = Path.Combine(sourceDir, name);
                var destination = Path.Combine(target, name);
                if (!File.Exists(destination) && File.Exists(source))
                {
                    File.Copy(source, destination);
                    restored++;
                }
            }

            if (restored > 0)
            {
                _logger.LogInformation("Restored {Count} missing cover files.", restored);
            }
        }

        private static User NewUser(string username, string email, DateTime createdAt) => new()
        {
            Username = username,
            NormalizedUsername = username.ToUpperInvariant(),
            Email = email,
            CreatedAt = createdAt,
        };

        private void SeedActivity(List<Novel> novels, List<User> users, DateTime now, Random random)
        {
            // Ratings: the first eight novels get a rating from every demo user so "top rated" (min. 3) is populated.
            foreach (var (novel, index) in novels.Select((n, i) => (n, i)))
            {
                foreach (var user in users)
                {
                    if (index >= 8 && random.NextDouble() < 0.6) continue;
                    var at = now.AddDays(-random.Next(1, 30));
                    _db.Ratings.Add(new Rating { User = user, Novel = novel, Value = random.Next(3, 6), CreatedAt = at, UpdatedAt = at });
                }
            }

            // Library and reading progress.
            var demo = users[0];
            foreach (var (novel, progress) in new[] { (novels[0], 0.4), (novels[5], 0.15), (novels[7], 1.0), (novels[10], 0.6) })
            {
                AddBookmark(demo, novel, progress, now.AddDays(-random.Next(0, 10)));
            }
            AddBookmark(users[1], novels[1], 0.5, now.AddDays(-2));
            AddBookmark(users[1], novels[6], 0.1, now.AddDays(-1));

            // Comments with a thread, a reply-to-reply mention, a soft-deleted root and a chapter comment.
            var first = novels[0];
            var root = Comment(first, users[1], "Czytam drugi raz i dalej robi wrażenie. Petroniusz to najlepsza postać tej książki.", now.AddDays(-6));
            var reply = Comment(first, users[2], "Zgadzam się, choć Winicjusz w pierwszych rozdziałach mocno irytuje.", now.AddDays(-5), root);
            Comment(first, users[0], "Irytuje, ale właśnie o to chodzi – ta przemiana jest sensem całej historii.", now.AddDays(-5).AddHours(3), root, reply.User);
            Comment(first, users[2], "Polecam wersję z przypisami, sporo łaciny po drodze.", now.AddDays(-3));
            var deleted = Comment(first, users[0], "Ten komentarz został usunięty przez autora.", now.AddDays(-4));
            deleted.IsDeleted = true;
            Comment(first, users[1], "Szkoda, że usunąłeś – to była ciekawa uwaga!", now.AddDays(-4).AddHours(2), deleted);

            var chapterOne = first.Chapters.First();
            Comment(first, users[0], "Świetny początek, od razu wiadomo, kim jest Petroniusz.", now.AddDays(-2), chapter: chapterOne);

            foreach (var novel in novels.Skip(1).Take(5))
            {
                Comment(novel, users[random.Next(users.Count)], "Klasyka, do której warto wracać. Dobrze się czyta w trybie nocnym.", now.AddDays(-random.Next(1, 20)));
            }

            // Views: historic total plus individual views from the last 10 days (for "featured").
            var today = DateOnly.FromDateTime(now);
            foreach (var novel in novels)
            {
                var recent = 0;
                for (var day = 0; day < 10; day++)
                {
                    var viewers = random.Next(0, 12);
                    for (var v = 0; v < viewers; v++)
                    {
                        _db.NovelViews.Add(new NovelView { Novel = novel, ViewerKey = $"a:seed-{v:D3}", Date = today.AddDays(-day) });
                        recent++;
                    }
                }
                novel.ViewCount = recent + random.Next(50, 2500);
            }
        }

        private void AddBookmark(User user, Novel novel, double progress, DateTime at)
        {
            var chapterIndex = Math.Clamp((int)Math.Ceiling(novel.Chapters.Count * progress) - 1, 0, novel.Chapters.Count - 1);
            _db.Bookmarks.Add(new Bookmark
            {
                User = user,
                Novel = novel,
                IsInLibrary = true,
                BookmarkedAt = at.AddDays(-3),
                LastChapterRead = novel.Chapters[chapterIndex],
                UpdatedAt = at,
            });
        }

        private Comment Comment(Novel novel, User user, string content, DateTime at, Comment? parent = null, User? replyTo = null, Chapter? chapter = null)
        {
            var comment = new Comment
            {
                Novel = novel,
                User = user,
                Content = content,
                CreatedAt = at,
                ParentComment = parent,
                ReplyToUser = replyTo,
                Chapter = chapter,
            };
            _db.Comments.Add(comment);
            return comment;
        }
    }
}
