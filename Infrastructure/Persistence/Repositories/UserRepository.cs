using Microsoft.EntityFrameworkCore;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Domain.Entities;
using Sigecur.Api.Infrastructure.Persistence;

namespace Sigecur.Api.Infrastructure.Persistence.Repositories;

public sealed class UserRepository(ApplicationDbContext db) : IUserRepository
{
    public async Task<User> CreateAsync(CreateUserData data, CancellationToken ct = default)
    {
        var user = new User(data.Email, data.Password, data.FirstName, data.LastName,
                            data.IsActive, data.TenantId);
        db.Users.Add(user);
        await db.SaveChangesAsync(ct);
        return user;
    }

    public async Task<User?> FindByIdAsync(Guid id, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct);

    public async Task<User?> FindByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<(IEnumerable<User> Users, int Total)> FindAllAsync(
        FindAllUsersParams p, CancellationToken ct = default)
    {
        var query = db.Users.AsQueryable();

        if (p.IsActive.HasValue)
            query = query.Where(u => u.IsActive == p.IsActive.Value);

        if (p.TenantId.HasValue)
            query = query.Where(u => u.TenantId == p.TenantId.Value);

        if (!string.IsNullOrWhiteSpace(p.Search))
        {
            var term = p.Search.ToLower();
            query = query.Where(u =>
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term) ||
                u.Email.ToLower().Contains(term));
        }

        var total = await query.CountAsync(ct);

        var allowedSort = new HashSet<string> { "createdAt", "updatedAt", "email", "firstName", "lastName" };
        var sortBy = allowedSort.Contains(p.SortBy) ? p.SortBy : "createdAt";
        var descending = p.SortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase);

        query = sortBy switch
        {
            "email"     => descending ? query.OrderByDescending(u => u.Email)     : query.OrderBy(u => u.Email),
            "firstName" => descending ? query.OrderByDescending(u => u.FirstName) : query.OrderBy(u => u.FirstName),
            "lastName"  => descending ? query.OrderByDescending(u => u.LastName)  : query.OrderBy(u => u.LastName),
            "updatedAt" => descending ? query.OrderByDescending(u => u.UpdatedAt) : query.OrderBy(u => u.UpdatedAt),
            _           => descending ? query.OrderByDescending(u => u.CreatedAt) : query.OrderBy(u => u.CreatedAt),
        };

        var users = await query
            .Skip((p.Page - 1) * p.Limit)
            .Take(p.Limit)
            .ToListAsync(ct);

        return (users, total);
    }

    public async Task<User> UpdateAsync(Guid id, UpdateUserData data, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([id], ct)
            ?? throw new KeyNotFoundException($"User {id} not found");

        user.Update(data.FirstName, data.LastName, data.IsActive);

        if (data.Password is not null)
            user.ChangePassword(data.Password);

        await db.SaveChangesAsync(ct);
        return user;
    }

    public async Task SoftDeleteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await db.Users.FindAsync([id], ct);
        if (user is null) return;

        user.DeletedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
        => await db.Users.AnyAsync(u => u.Email == email, ct);
}
