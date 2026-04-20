using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.Mappers;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Application.Users.UseCases;

public sealed class UpdateUserUseCase(IUserRepository userRepository)
{
    public async Task<UserResponseDto> ExecuteAsync(Guid id, UpdateUserDto dto, CancellationToken ct = default)
    {
        var existing = await userRepository.FindByIdAsync(id, ct);

        if (existing is null || existing.IsDeleted())
            throw new UserNotFoundException(id.ToString());

        var updated = await userRepository.UpdateAsync(id, new(
            dto.FirstName?.Trim(),
            dto.LastName?.Trim(),
            dto.IsActive
        ), ct);

        return UserMapper.ToResponseDto(updated);
    }
}
