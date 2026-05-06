namespace Sigecur.Api.Application.Common.Interfaces;

public record GeneratedTokens(
    string AccessToken,
    string RefreshToken,
    string TokenType,
    int ExpiresIn
);

public interface IJwtTokenService
{
    string GenerateAccessToken(Guid userId, string email, IEnumerable<string> roles, Guid? tenantId = null);
    GeneratedTokens GenerateTokenPair(Guid userId, string email, IEnumerable<string> roles, Guid? tenantId = null);
}
