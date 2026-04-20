using Microsoft.EntityFrameworkCore;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Domain.Entities;
using Sigecur.Api.Infrastructure.Persistence;

namespace Sigecur.Api.Infrastructure.Persistence.Repositories;

public sealed class RefreshTokenRepository(ApplicationDbContext db) : IRefreshTokenRepository
{
    public async Task CreateAsync(string tokenHash, Guid userId, DateTime expiresAt, CancellationToken ct = default)
    {
        var token = new RefreshToken(tokenHash, userId, expiresAt);
        db.RefreshTokens.Add(token);
        await db.SaveChangesAsync(ct);
    }

    public async Task<RefreshToken?> FindByHashAsync(string tokenHash, CancellationToken ct = default)
        => await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, ct);

    public async Task RevokeByHashAsync(string tokenHash, CancellationToken ct = default)
    {
        var token = await db.RefreshTokens.FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, ct);
        if (token is null) return;
        token.Revoke();
        await db.SaveChangesAsync(ct);
    }

    public async Task RevokeAllByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        await db.RefreshTokens
            .Where(rt => rt.UserId == userId && !rt.IsRevoked)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.IsRevoked, true), ct);
    }

    public async Task DeleteExpiredAsync(CancellationToken ct = default)
    {
        await db.RefreshTokens
            .Where(rt => rt.ExpiresAt < DateTime.UtcNow)
            .ExecuteDeleteAsync(ct);
    }
}
