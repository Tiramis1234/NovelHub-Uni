using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface ICommentService
    {
        Task<PagedResult<CommentDto>> ListAsync(string slug, int? chapterNumber, int? page, int? userId, CancellationToken ct = default);
        Task<CommentDto> CreateAsync(string slug, int userId, CreateCommentRequest request, CancellationToken ct = default);
        Task<CommentDto> EditAsync(int commentId, int userId, string? content, CancellationToken ct = default);
        Task DeleteAsync(int commentId, int userId, CancellationToken ct = default);
    }

    /// <summary>
    /// Comments under a novel or a chapter. Threads are one level deep: a reply to a reply is attached
    /// to the root comment and mentions the replied-to user. Deleting is soft: a deleted root with
    /// visible replies stays as a placeholder, otherwise it disappears.
    /// </summary>
    public sealed class CommentService : ICommentService
    {
        public const int PageSize = 20;

        private readonly ApplicationDBContext _db;
        private readonly TimeProvider _time;

        public CommentService(ApplicationDBContext db, TimeProvider time)
        {
            _db = db;
            _time = time;
        }

        public async Task<PagedResult<CommentDto>> ListAsync(string slug, int? chapterNumber, int? page, int? userId, CancellationToken ct = default)
        {
            var currentPage = page ?? 1;
            if (currentPage < 1)
            {
                throw new ValidationException("page", "Numer strony musi być większy lub równy 1.");
            }

            var novelId = await _db.GetNovelIdAsync(slug, ct);
            var chapterId = await ResolveChapterIdAsync(novelId, chapterNumber, ct);

            var roots = _db.Comments.AsNoTracking()
                .Where(c => c.NovelId == novelId && c.ChapterId == chapterId && c.ParentCommentId == null)
                .Where(c => !c.IsDeleted || c.Replies.Any(r => !r.IsDeleted));

            var total = await roots.CountAsync(ct);
            var rows = await roots
                .OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id)
                .Skip((currentPage - 1) * PageSize)
                .Take(PageSize)
                .Select(c => new
                {
                    Root = new CommentRow(c.Id, c.Content, c.UserId, c.User!.Username, null, c.CreatedAt, c.EditedAt, c.IsDeleted),
                    Replies = c.Replies.Where(r => !r.IsDeleted).OrderBy(r => r.CreatedAt).ThenBy(r => r.Id)
                        .Select(r => new CommentRow(r.Id, r.Content, r.UserId, r.User!.Username,
                            r.ReplyToUser != null ? r.ReplyToUser.Username : null, r.CreatedAt, r.EditedAt, r.IsDeleted))
                        .ToList()
                })
                .ToListAsync(ct);

            var now = Now();
            var items = rows.Select(r => ToDto(r.Root, r.Replies.Select(x => ToDto(x, Array.Empty<CommentDto>(), userId, now)).ToList(), userId, now)).ToList();
            return new PagedResult<CommentDto>(items, currentPage, PageSize, total);
        }

        public async Task<CommentDto> CreateAsync(string slug, int userId, CreateCommentRequest request, CancellationToken ct = default)
        {
            var content = CommentPolicy.NormalizeContent(request.Content);
            var novelId = await _db.GetNovelIdAsync(slug, ct);
            var chapterId = await ResolveChapterIdAsync(novelId, request.ChapterNumber, ct);

            int? rootId = null;
            int? replyToUserId = null;
            if (request.ParentId is { } parentId)
            {
                var parent = await _db.Comments.AsNoTracking()
                    .Where(c => c.Id == parentId && c.NovelId == novelId && c.ChapterId == chapterId && !c.IsDeleted)
                    .Select(c => new { c.Id, c.ParentCommentId, c.UserId })
                    .FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Nie znaleziono komentarza, na który odpowiadasz.");

                if (parent.ParentCommentId is { } parentsRoot)
                {
                    // Reply to a reply: keep the thread flat and mention the author of the reply.
                    rootId = parentsRoot;
                    replyToUserId = parent.UserId;
                }
                else
                {
                    rootId = parent.Id;
                }
            }

            var comment = new Comment
            {
                NovelId = novelId,
                ChapterId = chapterId,
                UserId = userId,
                Content = content,
                CreatedAt = Now(),
                ParentCommentId = rootId,
                ReplyToUserId = replyToUserId,
            };
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync(ct);

            return await GetDtoAsync(comment.Id, userId, ct);
        }

        public async Task<CommentDto> EditAsync(int commentId, int userId, string? content, CancellationToken ct = default)
        {
            var normalized = CommentPolicy.NormalizeContent(content);
            var comment = await FindOwnAsync(commentId, userId, ct);

            var now = Now();
            if (!CommentPolicy.IsWithinEditWindow(comment.CreatedAt, now))
            {
                throw new ForbiddenException($"Komentarz można edytować tylko przez {CommentPolicy.EditWindow.TotalMinutes:0} minut od dodania.");
            }

            comment.Content = normalized;
            comment.EditedAt = now;
            await _db.SaveChangesAsync(ct);
            return await GetDtoAsync(comment.Id, userId, ct);
        }

        public async Task DeleteAsync(int commentId, int userId, CancellationToken ct = default)
        {
            var comment = await FindOwnAsync(commentId, userId, ct);
            comment.IsDeleted = true;
            await _db.SaveChangesAsync(ct);
        }

        private async Task<Comment> FindOwnAsync(int commentId, int userId, CancellationToken ct)
        {
            var comment = await _db.Comments.FirstOrDefaultAsync(c => c.Id == commentId && !c.IsDeleted, ct)
                ?? throw new NotFoundException("Nie znaleziono komentarza.");
            if (comment.UserId != userId)
            {
                throw new ForbiddenException("Możesz zmieniać tylko własne komentarze.");
            }
            return comment;
        }

        private async Task<int?> ResolveChapterIdAsync(int novelId, int? chapterNumber, CancellationToken ct)
        {
            if (chapterNumber is null)
            {
                return null;
            }

            return await _db.Chapters.Where(c => c.NovelId == novelId && c.ChapterNumber == chapterNumber)
                .Select(c => (int?)c.Id).FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Nie znaleziono rozdziału.");
        }

        private async Task<CommentDto> GetDtoAsync(int commentId, int userId, CancellationToken ct)
        {
            var row = await _db.Comments.AsNoTracking()
                .Where(c => c.Id == commentId)
                .Select(c => new CommentRow(c.Id, c.Content, c.UserId, c.User!.Username,
                    c.ReplyToUser != null ? c.ReplyToUser.Username : null, c.CreatedAt, c.EditedAt, c.IsDeleted))
                .FirstAsync(ct);
            return ToDto(row, Array.Empty<CommentDto>(), userId, Now());
        }

        private DateTime Now() => _time.GetUtcNow().UtcDateTime;

        private sealed record CommentRow(
            int Id, string Content, int UserId, string Username, string? ReplyToUsername,
            DateTime CreatedAt, DateTime? EditedAt, bool IsDeleted);

        private static CommentDto ToDto(CommentRow row, IReadOnlyList<CommentDto> replies, int? viewerId, DateTime now)
        {
            if (row.IsDeleted)
            {
                return new CommentDto(row.Id, CommentPolicy.DeletedPlaceholder, null, null, row.CreatedAt, null, true, false, false, replies);
            }

            var own = viewerId == row.UserId;
            return new CommentDto(
                row.Id, row.Content, new CommentAuthorDto(row.UserId, row.Username), row.ReplyToUsername,
                row.CreatedAt, row.EditedAt, false,
                CanEdit: own && CommentPolicy.IsWithinEditWindow(row.CreatedAt, now),
                CanDelete: own,
                replies);
        }
    }
}
