using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface ILibraryService
    {
        Task<IReadOnlyList<LibraryItemDto>> GetLibraryAsync(int userId, CancellationToken ct = default);
        Task<ReadingStateDto> AddAsync(string slug, int userId, CancellationToken ct = default);
        Task<ReadingStateDto> RemoveAsync(string slug, int userId, CancellationToken ct = default);
        Task<ReadingStateDto> UpdateProgressAsync(string slug, int userId, int? chapterNumber, CancellationToken ct = default);
    }

    /// <summary>
    /// Library membership (explicit, idempotent add/remove) and reading progress (automatic, only moves forward).
    /// Progress is stored for any opened novel, but only library novels are listed.
    /// </summary>
    public sealed class LibraryService : ILibraryService
    {
        private readonly ApplicationDBContext _db;
        private readonly TimeProvider _time;

        public LibraryService(ApplicationDBContext db, TimeProvider time)
        {
            _db = db;
            _time = time;
        }

        public async Task<IReadOnlyList<LibraryItemDto>> GetLibraryAsync(int userId, CancellationToken ct = default)
        {
            return await _db.Bookmarks.AsNoTracking()
                .Where(b => b.UserId == userId && b.IsInLibrary)
                .OrderByDescending(b => b.UpdatedAt)
                .Select(b => new LibraryItemDto(
                    b.Novel!.Slug, b.Novel.Title, b.Novel.Author, b.Novel.CoverUrl, b.Novel.Chapters.Count,
                    b.LastChapterRead != null ? b.LastChapterRead.ChapterNumber : null,
                    b.LastChapterRead != null ? b.LastChapterRead.Title : null,
                    b.BookmarkedAt, b.UpdatedAt))
                .ToListAsync(ct);
        }

        public async Task<ReadingStateDto> AddAsync(string slug, int userId, CancellationToken ct = default)
        {
            var bookmark = await GetOrCreateAsync(slug, userId, ct);
            if (!bookmark.IsInLibrary)
            {
                var now = Now();
                bookmark.IsInLibrary = true;
                bookmark.BookmarkedAt = now;
                bookmark.UpdatedAt = now;
                await _db.SaveChangesAsync(ct);
            }
            return await StateAsync(bookmark, ct);
        }

        public async Task<ReadingStateDto> RemoveAsync(string slug, int userId, CancellationToken ct = default)
        {
            var novelId = await _db.GetNovelIdAsync(slug, ct);
            var bookmark = await _db.Bookmarks.FirstOrDefaultAsync(b => b.UserId == userId && b.NovelId == novelId, ct);
            if (bookmark is null)
            {
                return new ReadingStateDto(false, null);
            }

            if (bookmark.IsInLibrary)
            {
                bookmark.IsInLibrary = false;
                bookmark.BookmarkedAt = null;
                await _db.SaveChangesAsync(ct);
            }
            return await StateAsync(bookmark, ct);
        }

        public async Task<ReadingStateDto> UpdateProgressAsync(string slug, int userId, int? chapterNumber, CancellationToken ct = default)
        {
            if (chapterNumber is null or < 1)
            {
                throw new ValidationException("chapterNumber", "Numer rozdziału musi być większy lub równy 1.");
            }

            var bookmark = await GetOrCreateAsync(slug, userId, ct);
            var chapter = await _db.Chapters
                .Where(c => c.NovelId == bookmark.NovelId && c.ChapterNumber == chapterNumber)
                .Select(c => new { c.Id, c.ChapterNumber })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono rozdziału.");

            var current = bookmark.LastChapterReadId is { } lastId
                ? await _db.Chapters.Where(c => c.Id == lastId).Select(c => (int?)c.ChapterNumber).FirstOrDefaultAsync(ct)
                : null;

            if (ReadingProgressRule.ShouldAdvance(current, chapter.ChapterNumber))
            {
                bookmark.LastChapterReadId = chapter.Id;
                bookmark.UpdatedAt = Now();
                await _db.SaveChangesAsync(ct);
            }
            else if (bookmark.Id == 0)
            {
                await _db.SaveChangesAsync(ct);
            }

            return await StateAsync(bookmark, ct);
        }

        private async Task<Bookmark> GetOrCreateAsync(string slug, int userId, CancellationToken ct)
        {
            var novelId = await _db.GetNovelIdAsync(slug, ct);
            var bookmark = await _db.Bookmarks.FirstOrDefaultAsync(b => b.UserId == userId && b.NovelId == novelId, ct);
            if (bookmark is null)
            {
                bookmark = new Bookmark { UserId = userId, NovelId = novelId, UpdatedAt = Now() };
                _db.Bookmarks.Add(bookmark);
            }
            return bookmark;
        }

        private async Task<ReadingStateDto> StateAsync(Bookmark bookmark, CancellationToken ct)
        {
            int? last = bookmark.LastChapterReadId is { } id
                ? await _db.Chapters.Where(c => c.Id == id).Select(c => (int?)c.ChapterNumber).FirstOrDefaultAsync(ct)
                : null;
            return new ReadingStateDto(bookmark.IsInLibrary, last);
        }

        private DateTime Now() => _time.GetUtcNow().UtcDateTime;
    }
}
