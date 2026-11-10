using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using server.models;

namespace server.Services
{
    public sealed class JwtOptions
    {
        public const string Section = "Jwt";
        public const int MinKeyBytes = 32;

        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = "NovelHub";
        public string Audience { get; set; } = "NovelHub";
        public int LifetimeDays { get; set; } = 7;

        public SymmetricSecurityKey SigningKey()
        {
            var bytes = Encoding.UTF8.GetBytes(Key);
            if (bytes.Length < MinKeyBytes)
            {
                throw new InvalidOperationException($"Jwt:Key must be at least {MinKeyBytes} bytes long (set Jwt__Key / JWT_KEY).");
            }
            return new SymmetricSecurityKey(bytes);
        }
    }

    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) CreateToken(User user);
    }

    public sealed class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _options;
        private readonly TimeProvider _time;

        public JwtTokenService(IOptions<JwtOptions> options, TimeProvider time)
        {
            _options = options.Value;
            _time = time;
        }

        public (string Token, DateTime ExpiresAt) CreateToken(User user)
        {
            var now = _time.GetUtcNow().UtcDateTime;
            var expires = now.AddDays(_options.LifetimeDays);
            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                    new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString("N")),
                },
                notBefore: now,
                expires: expires,
                signingCredentials: new SigningCredentials(_options.SigningKey(), SecurityAlgorithms.HmacSha256));

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }
}
