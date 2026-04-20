using Sigecur.Api.Application.Users.DTOs;

namespace Sigecur.Api.Application.Auth.DTOs;

// ── Request DTOs ─────────────────────────────────────────────

public sealed class LoginDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}

public sealed class RegisterDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
}

public sealed class RefreshTokenDto
{
    public string RefreshToken { get; init; } = string.Empty;
}

// ── Response DTOs ─────────────────────────────────────────────

public sealed record TokensDto(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn
);

public sealed record AuthResponseDto(
    UserResponseDto User,
    TokensDto Tokens
);
