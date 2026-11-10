using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using server.data;
using server.Domain;
using server.Domain.Policies;
using server.Dtos;
using server.models;

namespace server.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
        Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
        Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken ct = default);
    }

    public sealed class AuthService : IAuthService
    {
        private readonly ApplicationDBContext _db;
        private readonly IPasswordHasher<User> _hasher;
        private readonly ITokenService _tokens;
        private readonly TimeProvider _time;

        public AuthService(ApplicationDBContext db, IPasswordHasher<User> hasher, ITokenService tokens, TimeProvider time)
        {
            _db = db;
            _hasher = hasher;
            _tokens = tokens;
            _time = time;
        }

        public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
        {
            var username = request.Username?.Trim() ?? string.Empty;
            var email = EmailPolicy.Normalize(request.Email);

            var errors = new Dictionary<string, string[]>();
            if (UsernamePolicy.Validate(username) is { } usernameError) errors["username"] = new[] { usernameError };
            if (EmailPolicy.Validate(email) is { } emailError) errors["email"] = new[] { emailError };
            if (PasswordPolicy.Validate(request.Password) is { } passwordError) errors["password"] = new[] { passwordError };
            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }

            var normalized = UsernamePolicy.Normalize(username);
            if (await _db.Users.AnyAsync(u => u.NormalizedUsername == normalized, ct))
            {
                throw new ConflictException("username", "Ta nazwa użytkownika jest już zajęta.");
            }
            if (await _db.Users.AnyAsync(u => u.Email == email, ct))
            {
                throw new ConflictException("email", "Konto z tym adresem e-mail już istnieje.");
            }

            var user = new User
            {
                Username = username,
                NormalizedUsername = normalized,
                Email = email,
                CreatedAt = _time.GetUtcNow().UtcDateTime,
            };
            user.PasswordHash = _hasher.HashPassword(user, request.Password!);
            _db.Users.Add(user);

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // Lost a race with a concurrent registration of the same username/e-mail.
                throw new ConflictException("username", "Ta nazwa użytkownika lub adres e-mail są już zajęte.");
            }

            return CreateResponse(user);
        }

        public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var login = request.Login?.Trim() ?? string.Empty;
            if (login.Length == 0 || string.IsNullOrEmpty(request.Password))
            {
                throw new InvalidCredentialsException();
            }

            User? user;
            if (login.Contains('@'))
            {
                var email = EmailPolicy.Normalize(login);
                user = await _db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
            }
            else
            {
                var normalized = UsernamePolicy.Normalize(login);
                user = await _db.Users.FirstOrDefaultAsync(u => u.NormalizedUsername == normalized, ct);
            }

            if (user is null || user.IsSystem || string.IsNullOrEmpty(user.PasswordHash))
            {
                throw new InvalidCredentialsException();
            }

            var now = _time.GetUtcNow().UtcDateTime;
            if (LoginLockoutPolicy.IsLocked(user.LockoutEnd, now))
            {
                throw new AccountLockedException(user.LockoutEnd!.Value);
            }

            var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                (user.FailedLoginAttempts, user.LockoutEnd) = LoginLockoutPolicy.RegisterFailure(user.FailedLoginAttempts, now);
                await _db.SaveChangesAsync(ct);
                throw new InvalidCredentialsException();
            }

            if (result == PasswordVerificationResult.SuccessRehashNeeded)
            {
                user.PasswordHash = _hasher.HashPassword(user, request.Password);
            }
            user.FailedLoginAttempts = 0;
            user.LockoutEnd = null;
            await _db.SaveChangesAsync(ct);

            return CreateResponse(user);
        }

        public async Task<UserDto> GetCurrentUserAsync(int userId, CancellationToken ct = default)
        {
            return await _db.Users.AsNoTracking()
                .Where(u => u.Id == userId && !u.IsSystem)
                .Select(u => new UserDto(u.Id, u.Username, u.Email, u.CreatedAt))
                .FirstOrDefaultAsync(ct)
                ?? throw new SessionExpiredException();
        }

        private AuthResponse CreateResponse(User user)
        {
            var (token, expiresAt) = _tokens.CreateToken(user);
            return new AuthResponse(token, expiresAt, new UserDto(user.Id, user.Username, user.Email, user.CreatedAt));
        }
    }
}
