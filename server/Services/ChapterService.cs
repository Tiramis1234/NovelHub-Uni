using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Dtos;

namespace server.Services
{
    public interface IChapterService
    {
        Task<ChapterDto> GetAsync(string novelSlug, int number, CancellationToken ct = default);
    }

    public sealed class ChapterService : IChapterService
    {
        private readonly ApplicationDBContext _db;

        public ChapterService(ApplicationDBContext db)
        {
            _db = db;
        }

        public async Task<ChapterDto> GetAsync(string novelSlug, int number, CancellationToken ct = default)
        {
            var novel = await _db.Novels.AsNoTracking()
                .Where(n => n.Slug == novelSlug)
                .Select(n => new { n.Id, n.Slug, n.Title })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono powieści.");

            var chapter = await _db.Chapters.AsNoTracking()
                .Where(c => c.NovelId == novel.Id && c.ChapterNumber == number)
                .Select(c => new { c.ChapterNumber, c.Title, c.Content })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono rozdziału.");

            var siblings = _db.Chapters.Where(c => c.NovelId == novel.Id);
            var previous = await siblings.Where(c => c.ChapterNumber < number).MaxAsync(c => (int?)c.ChapterNumber, ct);
            var next = await siblings.Where(c => c.ChapterNumber > number).MinAsync(c => (int?)c.ChapterNumber, ct);
            var count = await siblings.CountAsync(ct);

            return new ChapterDto(chapter.ChapterNumber, chapter.Title, chapter.Content, novel.Slug, novel.Title, count, previous, next);
        }
    }
}
