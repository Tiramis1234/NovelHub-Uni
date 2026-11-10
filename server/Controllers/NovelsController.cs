using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Domain.Policies;
using server.Dtos;
using server.Infrastructure;
using server.Services;

namespace server.Controllers
{
    [ApiController]
    [Route("api/novels")]
    public sealed class NovelsController : ControllerBase
    {
        public const string ViewerHeader = "X-Viewer-Id";

        private readonly INovelService _novels;
        private readonly IChapterService _chapters;
        private readonly IRatingService _ratings;
        private readonly IViewService _views;

        public NovelsController(INovelService novels, IChapterService chapters, IRatingService ratings, IViewService views)
        {
            _novels = novels;
            _chapters = chapters;
            _ratings = ratings;
            _views = views;
        }

        /// <summary>Catalog with search, genre/status filters, sorting and paging.</summary>
        [HttpGet]
        public Task<PagedResult<NovelCardDto>> Search(
            [FromQuery] string? q, [FromQuery] string? genres, [FromQuery] string? status,
            [FromQuery] string? sort, [FromQuery] int? page, [FromQuery] int? pageSize, CancellationToken ct) =>
            _novels.SearchAsync(new CatalogQuery(q, genres, status, sort, page, pageSize), ct);

        /// <summary>Most viewed novels in the last 7 days.</summary>
        [HttpGet("featured")]
        public Task<IReadOnlyList<NovelCardDto>> Featured([FromQuery] int limit = 5, CancellationToken ct = default) =>
            _novels.GetFeaturedAsync(limit, ct);

        [HttpGet("recently-updated")]
        public Task<IReadOnlyList<NovelCardDto>> RecentlyUpdated([FromQuery] int limit = 10, CancellationToken ct = default) =>
            _novels.GetRecentlyUpdatedAsync(limit, ct);

        /// <summary>Highest average rating among novels with at least 3 ratings.</summary>
        [HttpGet("top-rated")]
        public Task<IReadOnlyList<NovelCardDto>> TopRated([FromQuery] int limit = 12, CancellationToken ct = default) =>
            _novels.GetTopRatedAsync(limit, ct);

        /// <summary>Up to 5 quick-search suggestions (query of at least 2 characters).</summary>
        [HttpGet("suggest")]
        public Task<IReadOnlyList<NovelSuggestionDto>> Suggest([FromQuery] string? q, CancellationToken ct) =>
            _novels.SuggestAsync(q, ct);

        [HttpGet("{slug}")]
        public Task<NovelDetailsDto> Get(string slug, CancellationToken ct) =>
            _novels.GetBySlugAsync(slug, User.GetUserId(), ct);

        /// <summary>
        /// Counts a view: once per viewer per UTC day. Signed-in users are identified by account,
        /// anonymous ones by the X-Viewer-Id header (8–64 characters: letters, digits, hyphen).
        /// </summary>
        [HttpPost("{slug}/views")]
        public Task<ViewResultDto> RecordView(string slug, [FromHeader(Name = ViewerHeader)] string? viewerId, CancellationToken ct) =>
            _views.RecordAsync(slug, User.GetUserId(), viewerId, ct);

        /// <summary>Creates or replaces the current user's rating (1–5).</summary>
        [Authorize]
        [HttpPut("{slug}/rating")]
        public Task<RatingSummaryDto> Rate(string slug, RatingRequest request, CancellationToken ct) =>
            _ratings.SetAsync(slug, User.GetRequiredUserId(), request.Value, ct);

        [Authorize]
        [HttpDelete("{slug}/rating")]
        public Task<RatingSummaryDto> RemoveRating(string slug, CancellationToken ct) =>
            _ratings.RemoveAsync(slug, User.GetRequiredUserId(), ct);

        [HttpGet("{slug}/chapters/{number:int}")]
        public Task<ChapterDto> GetChapter(string slug, int number, CancellationToken ct) =>
            _chapters.GetAsync(slug, number, ct);
    }
}
