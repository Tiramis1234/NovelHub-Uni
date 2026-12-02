using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dtos;
using server.Infrastructure;
using server.Services;

namespace server.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public sealed class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        public async Task<ActionResult<AuthResponse>> Register(RegisterRequest request, CancellationToken ct)
        {
            var response = await _auth.RegisterAsync(request, ct);
            return CreatedAtAction(nameof(Me), null, response);
        }

        [HttpPost("login")]
        public Task<AuthResponse> Login(LoginRequest request, CancellationToken ct) => _auth.LoginAsync(request, ct);

        [Authorize]
        [HttpGet("me")]
        public Task<UserDto> Me(CancellationToken ct) => _auth.GetCurrentUserAsync(User.GetRequiredUserId(), ct);
    }
}
