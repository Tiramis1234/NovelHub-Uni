using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using server.Dtos;
using server.Infrastructure;
using server.Services;

namespace server.Controllers
{
    [ApiController]
    public sealed class CommentsController : ControllerBase
    {
        public const string RateLimitPolicy = "comments";

        private readonly ICommentService _comments;

        public CommentsController(ICommentService comments)
        {
            _comments = comments;
        }

        /// <summary>Comment threads of a novel (or of one chapter when <paramref name="chapter"/> is set), 20 per page.</summary>
        [HttpGet("api/novels/{slug}/comments")]
        public Task<PagedResult<CommentDto>> List(string slug, [FromQuery] int? chapter, [FromQuery] int? page, CancellationToken ct) =>
            _comments.ListAsync(slug, chapter, page, User.GetUserId(), ct);

        [Authorize]
        [EnableRateLimiting(RateLimitPolicy)]
        [HttpPost("api/novels/{slug}/comments")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<CommentDto>> Create(string slug, CreateCommentRequest request, CancellationToken ct)
        {
            var comment = await _comments.CreateAsync(slug, User.GetRequiredUserId(), request, ct);
            return StatusCode(StatusCodes.Status201Created, comment);
        }

        [Authorize]
        [HttpPut("api/comments/{id:int}")]
        public Task<CommentDto> Edit(int id, EditCommentRequest request, CancellationToken ct) =>
            _comments.EditAsync(id, User.GetRequiredUserId(), request.Content, ct);

        [Authorize]
        [HttpDelete("api/comments/{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            await _comments.DeleteAsync(id, User.GetRequiredUserId(), ct);
            return NoContent();
        }
    }
}
