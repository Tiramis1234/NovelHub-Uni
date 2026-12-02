using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface IViewService
    {
        Task<ViewResultDto> RecordAsync(string slug, int? userId, string? browserId, CancellationToken ct = default);
    }

    public sealed class ViewService : IViewService
    {
        private readonly ApplicationDBContext _db;
        private readonly TimeProvider _time;

        public ViewService(ApplicationDBContext db, TimeProvider time)
        {
            _db = db;
            _time = time;
        }

        public async Task<ViewResultDto> RecordAsync(string slug, int? userId, string? browserId, CancellationToken ct = default)
        {
            var novelId = await _db.GetNovelIdAsync(slug, ct);
            var viewerKey = ViewerKeyPolicy.Resolve(userId, browserId);
            var counted = false;

            if (viewerKey is not null)
            {
                var today = DateOnly.FromDateTime(_time.GetUtcNow().UtcDateTime);
                var exists = await _db.NovelViews.AnyAsync(v => v.NovelId == novelId && v.ViewerKey == viewerKey && v.Date == today, ct);
                if (!exists)
                {
                    _db.NovelViews.Add(new NovelView { NovelId = novelId, ViewerKey = viewerKey, Date = today });
                    try
                    {
                        await _db.SaveChangesAsync(ct);
                        await _db.Novels.Where(n => n.Id == novelId)
                            .ExecuteUpdateAsync(s => s.SetProperty(n => n.ViewCount, n => n.ViewCount + 1), ct);
                        counted = true;
                    }
                    catch (DbUpdateException)
                    {
                        // Concurrent request already counted this viewer today (unique index).
                        _db.ChangeTracker.Clear();
                    }
                }
            }

            var viewCount = await _db.Novels.Where(n => n.Id == novelId).Select(n => n.ViewCount).FirstAsync(ct);
            return new ViewResultDto(counted, viewCount);
        }
    }
}
