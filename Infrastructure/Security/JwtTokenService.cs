using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Common.Settings;

namespace Sigecur.Api.Infrastructure.Security;

public sealed class JwtTokenService(IOptions<JwtSettings> options) : IJwtTokenService
{
    private readonly JwtSettings _settings = options.Value;

    public string GenerateAccessToken(Guid userId, string email, IEnumerable<string> roles, Guid? tenantId = null)
    {
        var claims = BuildClaims(userId, email, roles, tenantId);
        return CreateToken(claims, _settings.AccessSecret, _settings.AccessExpiration);
    }

    public GeneratedTokens GenerateTokenPair(Guid userId, string email, IEnumerable<string> roles, Guid? tenantId = null)
    {
        var accessToken = GenerateAccessToken(userId, email, roles, tenantId);
        var refreshToken = Guid.NewGuid().ToString();  // Token opaco UUID

        return new GeneratedTokens(
            accessToken,
            refreshToken,
            "Bearer",
            (int)_settings.AccessExpiration.TotalSeconds
        );
    }

    private List<Claim> BuildClaims(Guid userId, string email, IEnumerable<string> roles, Guid? tenantId)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(JwtRegisteredClaimNames.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        if (tenantId.HasValue)
            claims.Add(new Claim("tenant_id", tenantId.Value.ToString()));

        return claims;
    }

    private string CreateToken(IEnumerable<Claim> claims, string secret, TimeSpan expiration)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            expires: DateTime.UtcNow.Add(expiration),
            claims: claims,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
