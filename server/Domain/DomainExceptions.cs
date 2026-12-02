namespace server.Domain
{
    /// <summary>Base class for business-rule violations. Mapped to RFC 7807 problem details.</summary>
    public abstract class DomainException : Exception
    {
        protected DomainException(string message) : base(message) { }

        public abstract int StatusCode { get; }
        public abstract string Title { get; }
    }

    public sealed class NotFoundException : DomainException
    {
        public NotFoundException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status404NotFound;
        public override string Title => "Nie znaleziono";
    }

    public sealed class ValidationException : DomainException
    {
        public ValidationException(string field, string message)
            : this(new Dictionary<string, string[]> { [field] = new[] { message } }) { }

        public ValidationException(IReadOnlyDictionary<string, string[]> errors)
            : base(string.Join(" ", errors.Values.SelectMany(v => v)))
        {
            Errors = errors;
        }

        public IReadOnlyDictionary<string, string[]> Errors { get; }
        public override int StatusCode => StatusCodes.Status400BadRequest;
        public override string Title => "Nieprawidłowe dane";
    }

    public sealed class ConflictException : DomainException
    {
        public ConflictException(string field, string message) : base(message) { Field = field; }
        public string Field { get; }
        public override int StatusCode => StatusCodes.Status409Conflict;
        public override string Title => "Konflikt";
    }

    public sealed class ForbiddenException : DomainException
    {
        public ForbiddenException(string message) : base(message) { }
        public override int StatusCode => StatusCodes.Status403Forbidden;
        public override string Title => "Brak uprawnień";
    }

    public sealed class InvalidCredentialsException : DomainException
    {
        public const string DefaultMessage = "Nieprawidłowy login lub hasło.";
        public InvalidCredentialsException() : base(DefaultMessage) { }
        public override int StatusCode => StatusCodes.Status401Unauthorized;
        public override string Title => "Logowanie nieudane";
    }

    public sealed class AccountLockedException : DomainException
    {
        public AccountLockedException(DateTime lockoutEnd)
            : base($"Konto jest tymczasowo zablokowane do {lockoutEnd:HH:mm} UTC po zbyt wielu nieudanych próbach logowania.")
        {
            LockoutEnd = lockoutEnd;
        }

        public DateTime LockoutEnd { get; }
        public override int StatusCode => StatusCodes.Status423Locked;
        public override string Title => "Konto zablokowane";
    }
}

namespace server.Domain
{
    /// <summary>The token is valid but its user no longer exists.</summary>
    public sealed class SessionExpiredException : DomainException
    {
        public SessionExpiredException() : base("Sesja wygasła. Zaloguj się ponownie.") { }
        public override int StatusCode => StatusCodes.Status401Unauthorized;
        public override string Title => "Sesja wygasła";
    }
}
