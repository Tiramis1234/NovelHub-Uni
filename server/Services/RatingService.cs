using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface IRatingService
    {
        Task<RatingSummaryDto> SetAsync(string slug, int userId, int? value, CancellationToken ct = default);
        Task<RatingSummaryDto> RemoveAsync(string slug, int userId, CancellationToken ct = default);
    }

    public sealed class RatingService : IRatingService
    {
        private readonly ApplicationDBContext _db;
        private readonly TimeProvider _time;

        public RatingService(ApplicationDBContext db, TimeProvider time)
        {
            _db = db;
            _time = time;
        }

        public async Task<RatingSummaryDto> SetAsync(string slug, int userId, int? value, CancellationToken ct = default)
        {
            if (RatingPolicy.Validate(value) is { } error)
            {
                throw new ValidationException("value", error);
            }

            var novel = await _db.Novels.Where(n => n.Slug == slug).Select(n => new { n.Id, n.UserId }).FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono powieści.");
            if (novel.UserId == userId)
            {
                throw new ForbiddenException("Nie możesz ocenić własnej powieści.");
            }

            var now = _time.GetUtcNow().UtcDateTime;
            var rating = await _db.Ratings.FirstOrDefaultAsync(r => r.NovelId == novel.Id && r.UserId == userId, ct);
            if (rating is null)
            {
                _db.Ratings.Add(new Rating { NovelId = novel.Id, UserId = userId, Value = value!.Value, CreatedAt = now, UpdatedAt = now });
            }
            else
            {
                rating.Value = value!.Value;
                rating.UpdatedAt = now;
            }

            await _db.SaveChangesAsync(ct);
            return await SummaryAsync(novel.Id, userId, ct);
        }

        public async Task<RatingSummaryDto> RemoveAsync(string slug, int userId, CancellationToken ct = default)
        {
            var novelId = await _db.GetNovelIdAsync(slug, ct);
            await _db.Ratings.Where(r => r.NovelId == novelId && r.UserId == userId).ExecuteDeleteAsync(ct);
            return await SummaryAsync(novelId, userId, ct);
        }

        private async Task<RatingSummaryDto> SummaryAsync(int novelId, int userId, CancellationToken ct)
        {
            var stats = await _db.Ratings.Where(r => r.NovelId == novelId)
                .GroupBy(_ => 1)
                .Select(g => new { Count = g.Count(), Average = g.Average(r => (double)r.Value) })
                .FirstOrDefaultAsync(ct);
            var mine = await _db.Ratings.Where(r => r.NovelId == novelId && r.UserId == userId)
                .Select(r => (int?)r.Value).FirstOrDefaultAsync(ct);

            var count = stats?.Count ?? 0;
            return new RatingSummaryDto(RatingMath.RoundAverage(stats?.Average, count), count, mine);
        }
    }
}
