using Sigecur.Api.Domain.Entities;

namespace Sigecur.Api.Application.Common.Interfaces;

// ============================================================
// Puerto del repositorio de usuarios.
// El dominio depende de esta abstracción, no de EF Core.
// ============================================================

public record CreateUserData(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    bool IsActive = true,
    Guid? TenantId = null
);

public record UpdateUserData(
    string? FirstName = null,
    string? LastName = null,
    bool? IsActive = null,
    string? Password = null
);

public record FindAllUsersParams(
    int Page,
    int Limit,
    string SortBy = "createdAt",
    string SortOrder = "desc",
    string? Search = null,
    bool? IsActive = null,
    Guid? TenantId = null
);

public interface IUserRepository
{
    Task<User> CreateAsync(CreateUserData data, CancellationToken ct = default);
    Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default);
    Task<User?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<(IEnumerable<User> Users, int Total)> FindAllAsync(FindAllUsersParams p, CancellationToken ct = default);
    Task<User> UpdateAsync(Guid id, UpdateUserData data, CancellationToken ct = default);
    Task SoftDeleteAsync(Guid id, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
}
