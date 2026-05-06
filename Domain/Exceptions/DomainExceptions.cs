namespace Sigecur.Api.Domain.Exceptions;

// ============================================================
// Jerarquía de excepciones de dominio.
// El GlobalExceptionFilter mapea DomainException → respuesta HTTP.
// No tienen dependencias de ASP.NET: el status code es un int.
// ============================================================

public abstract class DomainException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }

    protected DomainException(string message, string errorCode, int statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

// ── Users ────────────────────────────────────────────────────

public sealed class UserNotFoundException : DomainException
{
    public UserNotFoundException(string identifier)
        : base($"User not found: {identifier}", "USER_NOT_FOUND", 404) { }
}

public sealed class UserAlreadyExistsException : DomainException
{
    public UserAlreadyExistsException(string email)
        : base($"User with email '{email}' already exists", "USER_ALREADY_EXISTS", 409) { }
}

public sealed class UserInactiveException : DomainException
{
    public UserInactiveException()
        : base("User account is inactive or has been deleted", "USER_INACTIVE", 404) { }
}

// ── Auth ─────────────────────────────────────────────────────

public sealed class InvalidCredentialsException : DomainException
{
    public InvalidCredentialsException()
        : base("Invalid email or password", "INVALID_CREDENTIALS", 401) { }
}

public sealed class InvalidRefreshTokenException : DomainException
{
    public InvalidRefreshTokenException()
        : base("Refresh token is invalid, expired, or has been revoked", "INVALID_REFRESH_TOKEN", 401) { }
}

public sealed class AccountInactiveException : DomainException
{
    public AccountInactiveException()
        : base("This account is inactive. Please contact support.", "ACCOUNT_INACTIVE", 401) { }
}
