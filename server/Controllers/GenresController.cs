using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Services;

namespace server.Controllers
{
    [ApiController]
    [Route("api/genres")]
    public sealed class GenresController : ControllerBase
    {
        private readonly INovelService _novels;

        public GenresController(INovelService novels)
        {
            _novels = novels;
        }

        [HttpGet]
        public Task<IReadOnlyList<GenreWithCountDto>> GetAll(CancellationToken ct) => _novels.GetGenresAsync(ct);
    }
}
