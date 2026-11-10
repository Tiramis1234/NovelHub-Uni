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
        private readonly INovelService _novels;
        private readonly IChapterService _chapters;

        public NovelsController(INovelService novels, IChapterService chapters)
        {
            _novels = novels;
            _chapters = chapters;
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

        [HttpGet("{slug}/chapters/{number:int}")]
        public Task<ChapterDto> GetChapter(string slug, int number, CancellationToken ct) =>
            _chapters.GetAsync(slug, number, ct);
    }
}
