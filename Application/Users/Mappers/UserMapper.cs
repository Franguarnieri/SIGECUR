using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Domain.Entities;

namespace Sigecur.Api.Application.Users.Mappers;

public static class UserMapper
{
    public static UserResponseDto ToResponseDto(User user) => new(
        user.Id,
        user.Email,
        user.FirstName,
        user.LastName,
        user.FullName,
        user.IsActive,
        user.TenantId,
        user.CreatedAt,
        user.UpdatedAt
    );
}
