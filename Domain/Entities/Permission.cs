using Sigecur.Api.Domain.Common;

namespace Sigecur.Api.Domain.Entities;

public class Permission : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Resource { get; private set; } = string.Empty;
    public string Action { get; private set; } = string.Empty;
    public string? Description { get; private set; }

    public ICollection<RolePermission> RolePermissions { get; private set; } = [];

    private Permission() { }

    public Permission(string resource, string action, string? description = null)
    {
        Resource = resource.ToLowerInvariant().Trim();
        Action = action.ToLowerInvariant().Trim();
        Name = $"{Resource}:{Action}";
        Description = description;
    }

    public string Key => $"{Resource}:{Action}";
}
