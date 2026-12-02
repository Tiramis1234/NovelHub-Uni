using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface INovelService
    {
        Task<PagedResult<NovelCardDto>> SearchAsync(CatalogQuery query, CancellationToken ct = default);
        Task<IReadOnlyList<NovelCardDto>> GetFeaturedAsync(int limit, CancellationToken ct = default);
        Task<IReadOnlyList<NovelCardDto>> GetRecentlyUpdatedAsync(int limit, CancellationToken ct = default);
        Task<IReadOnlyList<NovelCardDto>> GetTopRatedAsync(int limit, CancellationToken ct = default);
        Task<IReadOnlyList<NovelSuggestionDto>> SuggestAsync(string? q, CancellationToken ct = default);
        Task<NovelDetailsDto> GetBySlugAsync(string slug, int? userId, CancellationToken ct = default);
        Task<IReadOnlyList<GenreWithCountDto>> GetGenresAsync(CancellationToken ct = default);
    }

    public sealed class NovelService : INovelService
    {
        public const int FeaturedWindowDays = 7;
        public const int MaxListLimit = 24;
        public const int SuggestionLimit = 5;
        public const int SynopsisLength = 220;

        private readonly ApplicationDBContext _db;
        private readonly TimeProvider _time;

        public NovelService(ApplicationDBContext db, TimeProvider time)
        {
            _db = db;
            _time = time;
        }

        public async Task<PagedResult<NovelCardDto>> SearchAsync(CatalogQuery query, CancellationToken ct = default)
        {
            var criteria = CatalogQueryPolicy.Parse(query);
            IQueryable<Novel> novels = _db.Novels.AsNoTracking();

            if (criteria.Search is { } search)
            {
                novels = novels.Where(n => n.Title.Contains(search) || n.Author.Contains(search));
            }

            foreach (var genre in criteria.GenreSlugs)
            {
                novels = novels.Where(n => n.Genres.Any(g => g.Slug == genre));
            }

            if (criteria.Status is { } status)
            {
                novels = novels.Where(n => n.Status == status);
            }

            novels = criteria.Sort switch
            {
                CatalogSort.Popular => novels.OrderByDescending(n => n.ViewCount).ThenBy(n => n.Title),
                CatalogSort.Rating => novels
                    .OrderByDescending(n => n.Ratings.Average(r => (double?)r.Value) ?? 0)
                    .ThenByDescending(n => n.Ratings.Count)
                    .ThenBy(n => n.Title),
                CatalogSort.Title => novels.OrderBy(n => n.Title),
                CatalogSort.Newest => novels.OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Title),
                _ => novels.OrderByDescending(n => n.UpdatedAt).ThenBy(n => n.Title)
            };

            var total = await novels.CountAsync(ct);
            var rows = await novels
                .Skip((criteria.Page - 1) * criteria.PageSize)
                .Take(criteria.PageSize)
                .Select(CardProjection)
                .ToListAsync(ct);

            return new PagedResult<NovelCardDto>(rows.Select(ToCard).ToList(), criteria.Page, criteria.PageSize, total);
        }

        public async Task<IReadOnlyList<NovelCardDto>> GetFeaturedAsync(int limit, CancellationToken ct = default)
        {
            var from = Today().AddDays(-(FeaturedWindowDays - 1));
            var rows = await _db.Novels.AsNoTracking()
                .OrderByDescending(n => _db.NovelViews.Count(v => v.NovelId == n.Id && v.Date >= from))
                .ThenByDescending(n => n.ViewCount)
                .ThenBy(n => n.Title)
                .Take(ClampLimit(limit))
                .Select(CardProjection)
                .ToListAsync(ct);
            return rows.Select(ToCard).ToList();
        }

        public async Task<IReadOnlyList<NovelCardDto>> GetRecentlyUpdatedAsync(int limit, CancellationToken ct = default)
        {
            var rows = await _db.Novels.AsNoTracking()
                .OrderByDescending(n => n.UpdatedAt)
                .ThenBy(n => n.Title)
                .Take(ClampLimit(limit))
                .Select(CardProjection)
                .ToListAsync(ct);
            return rows.Select(ToCard).ToList();
        }

        public async Task<IReadOnlyList<NovelCardDto>> GetTopRatedAsync(int limit, CancellationToken ct = default)
        {
            var rows = await _db.Novels.AsNoTracking()
                .Where(n => n.Ratings.Count >= RatingMath.TopRatedMinimumCount)
                .OrderByDescending(n => n.Ratings.Average(r => (double)r.Value))
                .ThenByDescending(n => n.Ratings.Count)
                .ThenBy(n => n.Title)
                .Take(ClampLimit(limit))
                .Select(CardProjection)
                .ToListAsync(ct);
            return rows.Select(ToCard).ToList();
        }

        public async Task<IReadOnlyList<NovelSuggestionDto>> SuggestAsync(string? q, CancellationToken ct = default)
        {
            var search = q?.Trim();
            if (search is null || search.Length < CatalogQueryPolicy.MinSearchLength)
            {
                return Array.Empty<NovelSuggestionDto>();
            }

            return await _db.Novels.AsNoTracking()
                .Where(n => n.Title.Contains(search) || n.Author.Contains(search))
                .OrderByDescending(n => n.ViewCount)
                .ThenBy(n => n.Title)
                .Take(SuggestionLimit)
                .Select(n => new NovelSuggestionDto(n.Slug, n.Title, n.Author, n.CoverUrl))
                .ToListAsync(ct);
        }

        public async Task<NovelDetailsDto> GetBySlugAsync(string slug, int? userId, CancellationToken ct = default)
        {
            var novel = await _db.Novels.AsNoTracking()
                .Where(n => n.Slug == slug)
                .Select(n => new
                {
                    n.Id, n.Slug, n.Title, n.Author, n.Description, n.CoverUrl, n.CoverAttribution,
                    n.SourceUrl, n.License, n.Status, n.ViewCount, n.CreatedAt, n.UpdatedAt,
                    Genres = n.Genres.OrderBy(g => g.Name).Select(g => new GenreDto(g.Slug, g.Name)).ToList(),
                    RatingCount = n.Ratings.Count,
                    RatingAverage = n.Ratings.Average(r => (double?)r.Value),
                    MyRating = userId == null ? null : n.Ratings.Where(r => r.UserId == userId).Select(r => (int?)r.Value).FirstOrDefault(),
                    Chapters = n.Chapters.OrderBy(c => c.ChapterNumber)
                        .Select(c => new ChapterListItemDto(c.ChapterNumber, c.Title, c.CreatedAt)).ToList()
                })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono powieści.");

            ReadingStateDto? reading = null;
            if (userId is not null)
            {
                reading = await _db.Bookmarks.AsNoTracking()
                    .Where(b => b.UserId == userId && b.NovelId == novel.Id)
                    .Select(b => new ReadingStateDto(b.IsInLibrary, b.LastChapterRead != null ? b.LastChapterRead.ChapterNumber : null))
                    .FirstOrDefaultAsync(ct)
                    ?? new ReadingStateDto(false, null);
            }

            return new NovelDetailsDto(
                novel.Id, novel.Slug, novel.Title, novel.Author, novel.Description, novel.CoverUrl,
                novel.CoverAttribution, novel.SourceUrl, novel.License, novel.Status, novel.Genres,
                new RatingSummaryDto(RatingMath.RoundAverage(novel.RatingAverage, novel.RatingCount), novel.RatingCount, novel.MyRating),
                novel.ViewCount, novel.CreatedAt, novel.UpdatedAt, novel.Chapters, reading);
        }

        public async Task<IReadOnlyList<GenreWithCountDto>> GetGenresAsync(CancellationToken ct = default)
        {
            return await _db.Genres.AsNoTracking()
                .OrderBy(g => g.Name)
                .Select(g => new GenreWithCountDto(g.Slug, g.Name, g.Novels.Count))
                .ToListAsync(ct);
        }

        private DateOnly Today() => DateOnly.FromDateTime(_time.GetUtcNow().UtcDateTime);

        private static int ClampLimit(int limit) => Math.Clamp(limit, 1, MaxListLimit);

        private sealed record CardRow(
            int Id, string Slug, string Title, string Author, string Description, string? CoverUrl,
            NovelStatus Status, List<GenreDto> Genres, double? RatingAverage, int RatingCount,
            int ViewCount, int ChapterCount, DateTime UpdatedAt, ChapterRefDto? LatestChapter);

        private static readonly Expression<Func<Novel, CardRow>> CardProjection = n => new CardRow(
            n.Id, n.Slug, n.Title, n.Author, n.Description, n.CoverUrl, n.Status,
            n.Genres.OrderBy(g => g.Name).Select(g => new GenreDto(g.Slug, g.Name)).ToList(),
            n.Ratings.Average(r => (double?)r.Value),
            n.Ratings.Count,
            n.ViewCount,
            n.Chapters.Count,
            n.UpdatedAt,
            n.Chapters.OrderByDescending(c => c.ChapterNumber)
                .Select(c => new ChapterRefDto(c.ChapterNumber, c.Title))
                .FirstOrDefault());

        private static NovelCardDto ToCard(CardRow r) => new(
            r.Id, r.Slug, r.Title, r.Author, Truncate(r.Description, SynopsisLength), r.CoverUrl, r.Status, r.Genres,
            RatingMath.RoundAverage(r.RatingAverage, r.RatingCount), r.RatingCount, r.ViewCount, r.ChapterCount,
            r.UpdatedAt, r.LatestChapter);

        internal static string Truncate(string text, int maxLength)
        {
            if (text.Length <= maxLength)
            {
                return text;
            }

            var cut = text[..maxLength];
            var lastSpace = cut.LastIndexOf(' ');
            return (lastSpace > maxLength / 2 ? cut[..lastSpace] : cut).TrimEnd(',', '.', ';', ':', ' ') + "…";
        }
    }
}
