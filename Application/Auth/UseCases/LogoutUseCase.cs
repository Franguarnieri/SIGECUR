using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Common.Utils;

namespace Sigecur.Api.Application.Auth.UseCases;

public sealed class LogoutUseCase(IRefreshTokenRepository refreshTokenRepository)
{
    public async Task ExecuteAsync(string rawToken, CancellationToken ct = default)
    {
        var tokenHash = TokenHasher.Hash(rawToken);
        await refreshTokenRepository.RevokeByHashAsync(tokenHash, ct);
    }

    public async Task ExecuteGlobalAsync(Guid userId, CancellationToken ct = default)
        => await refreshTokenRepository.RevokeAllByUserIdAsync(userId, ct);
}
