using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Infrastructure;
using server.Services;

namespace server.Controllers
{
    /// <summary>Data of the signed-in user: library, reading progress and profile.</summary>
    [ApiController]
    [Authorize]
    [Route("api/me")]
    public sealed class MeController : ControllerBase
    {
        private readonly ILibraryService _library;
        private readonly IProfileService _profile;

        public MeController(ILibraryService library, IProfileService profile)
        {
            _library = library;
            _profile = profile;
        }

        [HttpGet("library")]
        public Task<IReadOnlyList<LibraryItemDto>> Library(CancellationToken ct) =>
            _library.GetLibraryAsync(User.GetRequiredUserId(), ct);

        /// <summary>Adds the novel to the library. Idempotent.</summary>
        [HttpPut("library/{slug}")]
        public Task<ReadingStateDto> AddToLibrary(string slug, CancellationToken ct) =>
            _library.AddAsync(slug, User.GetRequiredUserId(), ct);

        /// <summary>Removes the novel from the library (reading progress is kept). Idempotent.</summary>
        [HttpDelete("library/{slug}")]
        public Task<ReadingStateDto> RemoveFromLibrary(string slug, CancellationToken ct) =>
            _library.RemoveAsync(slug, User.GetRequiredUserId(), ct);

        /// <summary>Records that a chapter was opened; progress only moves forward.</summary>
        [HttpPut("progress/{slug}")]
        public Task<ReadingStateDto> UpdateProgress(string slug, ProgressRequest request, CancellationToken ct) =>
            _library.UpdateProgressAsync(slug, User.GetRequiredUserId(), request.ChapterNumber, ct);

        [HttpGet("profile")]
        public Task<ProfileDto> Profile(CancellationToken ct) => _profile.GetAsync(User.GetRequiredUserId(), ct);
    }
}
