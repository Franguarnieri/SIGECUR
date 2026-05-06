using Microsoft.Extensions.Options;
using Sigecur.Api.Application.Auth.DTOs;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Common.Settings;
using Sigecur.Api.Application.Users.Mappers;
using Sigecur.Api.Application.Users.UseCases;
using Sigecur.Api.Domain.Exceptions;
using Sigecur.Api.Application.Common.Utils;

namespace Sigecur.Api.Application.Auth.UseCases;

public sealed class LoginUseCase(
    FindUserByEmailUseCase findUserByEmailUseCase,
    IPasswordHasher passwordHasher,
    IRefreshTokenRepository refreshTokenRepository,
    IJwtTokenService jwtTokenService,
    IOptions<JwtSettings> jwtOptions)
{
    public async Task<AuthResponseDto> ExecuteAsync(LoginDto dto, CancellationToken ct = default)
    {
        var user = await findUserByEmailUseCase.ExecuteAsync(dto.Email, ct);

        if (user is null)
            throw new InvalidCredentialsException();

        if (!passwordHasher.Verify(dto.Password, user.Password))
            throw new InvalidCredentialsException();

        if (!user.IsEnabled())
            throw new AccountInactiveException();

        var tokens = await GenerateAndPersistTokensAsync(user.Id, user.Email, [], ct);

        return new AuthResponseDto(UserMapper.ToResponseDto(user), tokens);
    }

    public async Task<TokensDto> GenerateAndPersistTokensAsync(
        Guid userId, string email, IEnumerable<string> roles,
        CancellationToken ct = default, Guid? tenantId = null)
    {
        var generated = jwtTokenService.GenerateTokenPair(userId, email, roles, tenantId);

        var tokenHash = TokenHasher.Hash(generated.RefreshToken);
        var expiresAt = DateTime.UtcNow.Add(jwtOptions.Value.RefreshExpiration);

        await refreshTokenRepository.CreateAsync(tokenHash, userId, expiresAt, ct);

        return new TokensDto(
            generated.AccessToken,
            generated.RefreshToken,
            generated.TokenType,
            generated.ExpiresIn
        );
    }
}
