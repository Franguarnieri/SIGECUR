using System.Security.Claims;

namespace Sigecur.Api.Presentation.Extensions;

/// <summary>
/// Extensiones para extraer datos del ClaimsPrincipal autenticado.
/// Equivalente al @CurrentUser() decorator de NestJS.
/// </summary>
public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal principal)
    {
        var sub = principal.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? principal.FindFirstValue("sub")
               ?? throw new InvalidOperationException("User ID claim not found");

        return Guid.Parse(sub);
    }

    public static string GetEmail(this ClaimsPrincipal principal)
        => principal.FindFirstValue(ClaimTypes.Email)
           ?? principal.FindFirstValue("email")
           ?? throw new InvalidOperationException("Email claim not found");

    public static IEnumerable<string> GetRoles(this ClaimsPrincipal principal)
        => principal.FindAll(ClaimTypes.Role).Select(c => c.Value);

    public static Guid? GetTenantId(this ClaimsPrincipal principal)
    {
        var value = principal.FindFirstValue("tenant_id");
        return value is not null ? Guid.Parse(value) : null;
    }
}
