using System.Text.RegularExpressions;

namespace server.Domain.Policies
{
    /// <summary>Username: 3–20 characters, letters A–Z/a–z, digits and underscore; unique case-insensitively.</summary>
    public static partial class UsernamePolicy
    {
        public const int MinLength = 3;
        public const int MaxLength = 20;

        public static string? Validate(string? username)
        {
            if (string.IsNullOrEmpty(username))
                return "Nazwa użytkownika jest wymagana.";
            if (username.Length < MinLength || username.Length > MaxLength)
                return $"Nazwa użytkownika musi mieć od {MinLength} do {MaxLength} znaków.";
            if (!Allowed().IsMatch(username))
                return "Nazwa użytkownika może zawierać tylko litery (bez polskich znaków), cyfry i podkreślnik.";
            return null;
        }

        public static string Normalize(string username) => username.ToUpperInvariant();

        [GeneratedRegex("^[A-Za-z0-9_]+$")]
        private static partial Regex Allowed();
    }

    /// <summary>E-mail: basic format check, max 254 characters, stored trimmed and lower-case.</summary>
    public static partial class EmailPolicy
    {
        public const int MaxLength = 254;

        public static string Normalize(string? email) => (email ?? string.Empty).Trim().ToLowerInvariant();

        /// <param name="normalizedEmail">Result of <see cref="Normalize"/>.</param>
        public static string? Validate(string normalizedEmail)
        {
            if (normalizedEmail.Length == 0)
                return "Adres e-mail jest wymagany.";
            if (normalizedEmail.Length > MaxLength || !Format().IsMatch(normalizedEmail))
                return "Podaj poprawny adres e-mail.";
            return null;
        }

        [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
        private static partial Regex Format();
    }

    /// <summary>Password: 8–128 characters with at least one letter and one digit.</summary>
    public static class PasswordPolicy
    {
        public const int MinLength = 8;
        public const int MaxLength = 128;

        public static string? Validate(string? password)
        {
            if (string.IsNullOrEmpty(password))
                return "Hasło jest wymagane.";
            if (password.Length < MinLength)
                return $"Hasło musi mieć co najmniej {MinLength} znaków.";
            if (password.Length > MaxLength)
                return $"Hasło może mieć najwyżej {MaxLength} znaków.";
            if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
                return "Hasło musi zawierać co najmniej jedną literę i jedną cyfrę.";
            return null;
        }
    }

    /// <summary>
    /// Brute-force protection: the 5th consecutive wrong password locks the account for 15 minutes.
    /// While locked every login attempt (even with the right password) is rejected.
    /// </summary>
    public static class LoginLockoutPolicy
    {
        public const int MaxFailedAttempts = 5;
        public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

        public static bool IsLocked(DateTime? lockoutEnd, DateTime now) => lockoutEnd is { } end && end > now;

        /// <summary>Returns the new state after a failed attempt.</summary>
        public static (int FailedAttempts, DateTime? LockoutEnd) RegisterFailure(int failedAttempts, DateTime now)
        {
            var attempts = failedAttempts + 1;
            return attempts >= MaxFailedAttempts ? (0, now + LockoutDuration) : (attempts, null);
        }
    }
}
