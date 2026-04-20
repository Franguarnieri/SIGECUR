using Sigecur.Api.Domain.Common;

namespace Sigecur.Api.Domain.Entities;

/// <summary>
/// Preparación para multi-tenancy. Inicialmente no se usa activamente.
/// </summary>
public class Tenant : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Slug { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;

    public ICollection<User> Users { get; private set; } = [];

    private Tenant() { }

    public Tenant(string name, string slug)
    {
        Name = name.Trim();
        Slug = slug.ToLowerInvariant().Trim();
        IsActive = true;
    }
}
