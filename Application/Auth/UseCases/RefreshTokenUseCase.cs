using Sigecur.Api.Application.Auth.DTOs;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Users.UseCases;
using Sigecur.Api.Domain.Exceptions;
using Sigecur.Api.Application.Common.Utils;

namespace Sigecur.Api.Application.Auth.UseCases;

/// <summary>
/// Refresh token con rotación (single-use).
/// El token usado se revoca y se emite un nuevo par.
/// </summary>
public sealed class RefreshTokenUseCase(
    IRefreshTokenRepository refreshTokenRepository,
    FindUserByIdUseCase findUserByIdUseCase,
    LoginUseCase loginUseCase)
{
    public async Task<TokensDto> ExecuteAsync(string rawToken, CancellationToken ct = default)
    {
        var tokenHash = TokenHasher.Hash(rawToken);
        var stored = await refreshTokenRepository.FindByHashAsync(tokenHash, ct);

        if (stored is null || !stored.IsValid())
        {
            if (stored is not null)
                await refreshTokenRepository.RevokeByHashAsync(tokenHash, ct);

            throw new InvalidRefreshTokenException();
        }

        var user = await findUserByIdUseCase.ExecuteAsync(stored.UserId, ct);

        if (!user.IsActive)
            throw new AccountInactiveException();

        // Rotar: revocar el token actual y emitir nuevos
        await refreshTokenRepository.RevokeByHashAsync(tokenHash, ct);

        return await loginUseCase.GenerateAndPersistTokensAsync(stored.UserId, user.Email, [], ct);
    }
}
