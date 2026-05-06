using Sigecur.Api.Domain.Common;

namespace Sigecur.Api.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public Guid? TenantId { get; private set; }

    // Navigation properties
    public Tenant? Tenant { get; private set; }
    public ICollection<UserRole> UserRoles { get; private set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; private set; } = [];

    // EF Core requiere constructor sin parámetros (privado para no romper encapsulamiento)
    private User() { }

    public User(string email, string password, string firstName, string lastName,
                bool isActive = true, Guid? tenantId = null)
    {
        Email = email.ToLowerInvariant().Trim();
        Password = password;
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        IsActive = isActive;
        TenantId = tenantId;
    }

    public string FullName => $"{FirstName} {LastName}".Trim();
    public bool IsEnabled() => IsActive && !IsDeleted();

    public void Update(string? firstName, string? lastName, bool? isActive)
    {
        if (firstName is not null) FirstName = firstName.Trim();
        if (lastName is not null) LastName = lastName.Trim();
        if (isActive.HasValue) IsActive = isActive.Value;
    }

    public void ChangePassword(string hashedPassword)
    {
        Password = hashedPassword;
    }
}
