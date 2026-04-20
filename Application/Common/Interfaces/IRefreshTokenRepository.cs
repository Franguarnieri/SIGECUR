using Sigecur.Api.Domain.Entities;

namespace Sigecur.Api.Application.Common.Interfaces;

public interface IRefreshTokenRepository
{
    Task CreateAsync(string tokenHash, Guid userId, DateTime expiresAt, CancellationToken ct = default);
    Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken ct = default);
    Task RevokeByHashAsync(string tokenHash, CancellationToken ct = default);
    Task RevokeAllByUserIdAsync(Guid userId, CancellationToken ct = default);
    Task DeleteExpiredAsync(CancellationToken ct = default);
}
