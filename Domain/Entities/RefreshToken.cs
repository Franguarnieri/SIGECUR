using Sigecur.Api.Domain.Common;

namespace Sigecur.Api.Domain.Entities;

/// <summary>
/// El campo TokenHash almacena SHA-256 del token opaco (UUID).
/// El token raw nunca se persiste en base de datos.
/// </summary>
public class RefreshToken : BaseEntity
{
    public string TokenHash { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public DateTime ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }

    public User User { get; private set; } = null!;

    private RefreshToken() { }

    public RefreshToken(string tokenHash, Guid userId, DateTime expiresAt)
    {
        TokenHash = tokenHash;
        UserId = userId;
        ExpiresAt = expiresAt;
        IsRevoked = false;
    }

    public bool IsExpired() => ExpiresAt < DateTime.UtcNow;
    public bool IsValid() => !IsRevoked && !IsExpired();

    public void Revoke() => IsRevoked = true;
}
