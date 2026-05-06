using Microsoft.EntityFrameworkCore;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Domain.Entities;

namespace Sigecur.Api.Infrastructure.Persistence;

/// <summary>
/// Seed inicial: roles ADMIN/USER, permisos base y usuario administrador.
/// Se ejecuta en Program.cs durante el arranque.
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db, IPasswordHasher passwordHasher)
    {
        await db.Database.MigrateAsync();

        if (await db.Roles.AnyAsync()) return; // ya sembrado

        var adminRole = new Role("ADMIN", "Administrador del sistema con acceso total");
        var userRole  = new Role("USER",  "Usuario estándar");
        db.Roles.AddRange(adminRole, userRole);

        var permissions = new[]
        {
            new Permission("users", "read",   "Ver usuarios"),
            new Permission("users", "write",  "Crear y editar usuarios"),
            new Permission("users", "delete", "Eliminar usuarios"),
            new Permission("roles", "read",   "Ver roles"),
            new Permission("roles", "write",  "Crear y editar roles"),
        };
        db.Permissions.AddRange(permissions);
        await db.SaveChangesAsync();

        foreach (var perm in permissions)
            db.RolePermissions.Add(new RolePermission { RoleId = adminRole.Id, PermissionId = perm.Id });

        var hashedPassword = passwordHasher.Hash("Admin1234!");
        var adminUser = new User("admin@sigecur.local", hashedPassword, "Admin", "Sistema");
        db.Users.Add(adminUser);
        await db.SaveChangesAsync();

        db.UserRoles.Add(new UserRole { UserId = adminUser.Id, RoleId = adminRole.Id });
        await db.SaveChangesAsync();
    }
}
