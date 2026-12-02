using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Dtos;

namespace server.Services
{
    public interface IProfileService
    {
        Task<ProfileDto> GetAsync(int userId, CancellationToken ct = default);
    }

    public sealed class ProfileService : IProfileService
    {
        private readonly ApplicationDBContext _db;

        public ProfileService(ApplicationDBContext db)
        {
            _db = db;
        }

        public async Task<ProfileDto> GetAsync(int userId, CancellationToken ct = default)
        {
            return await _db.Users.AsNoTracking()
                .Where(u => u.Id == userId && !u.IsSystem)
                .Select(u => new ProfileDto(
                    u.Username,
                    u.CreatedAt,
                    u.Bookmarks.Count(b => b.IsInLibrary),
                    u.Comments.Count(c => !c.IsDeleted),
                    u.Ratings.OrderByDescending(r => r.UpdatedAt)
                        .Select(r => new ProfileRatingDto(r.Novel!.Slug, r.Novel.Title, r.Novel.CoverUrl, r.Value, r.UpdatedAt))
                        .ToList()))
                .FirstOrDefaultAsync(ct)
                ?? throw new SessionExpiredException();
        }
    }
}
