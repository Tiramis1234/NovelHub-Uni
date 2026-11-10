using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;

namespace server.Services
{
    internal static class NovelLookup
    {
        public static async Task<int> GetNovelIdAsync(this ApplicationDBContext db, string slug, CancellationToken ct) =>
            await db.Novels.Where(n => n.Slug == slug).Select(n => (int?)n.Id).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Nie znaleziono powieści.");
    }
}
