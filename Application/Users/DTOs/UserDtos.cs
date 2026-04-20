namespace Sigecur.Api.Application.Users.DTOs;

// ── Request DTOs ─────────────────────────────────────────────

public sealed class CreateUserDto
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public bool IsActive { get; init; } = true;
    public Guid? TenantId { get; init; }
}

public sealed class UpdateUserDto
{
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    public bool? IsActive { get; init; }
}

public sealed class ListUsersQuery
{
    public int Page { get; init; } = 1;
    public int Limit { get; init; } = 10;
    public string? Search { get; init; }
    public bool? IsActive { get; init; }
    public string SortBy { get; init; } = "createdAt";
    public string SortOrder { get; init; } = "desc";
}

// ── Response DTO ─────────────────────────────────────────────

public sealed record UserResponseDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    bool IsActive,
    Guid? TenantId,
    DateTime CreatedAt,
    DateTime UpdatedAt
);
