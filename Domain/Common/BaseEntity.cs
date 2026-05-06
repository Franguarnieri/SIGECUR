namespace Sigecur.Api.Domain.Common;

/// <summary>
/// Entidad base de dominio. Sin dependencias de infraestructura.
/// UpdatedAt es actualizado automáticamente por ApplicationDbContext.SaveChanges.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted() => DeletedAt.HasValue;
}
