using Sigecur.Api.Domain.Common;

namespace Sigecur.Api.Domain.Entities;

public class Role : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } = true;

    public ICollection<UserRole> UserRoles { get; private set; } = [];
    public ICollection<RolePermission> RolePermissions { get; private set; } = [];

    private Role() { }

    public Role(string name, string? description = null)
    {
        Name = name.ToUpperInvariant().Trim();
        Description = description;
        IsActive = true;
    }
}
