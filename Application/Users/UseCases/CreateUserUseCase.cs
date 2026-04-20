using Microsoft.Extensions.Options;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Common.Settings;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.Mappers;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Application.Users.UseCases;

public sealed class CreateUserUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IOptions<SecuritySettings> securityOptions)
{
    public async Task<UserResponseDto> ExecuteAsync(CreateUserDto dto, CancellationToken ct = default)
    {
        if (await userRepository.ExistsByEmailAsync(dto.Email, ct))
            throw new UserAlreadyExistsException(dto.Email);

        var hashedPassword = passwordHasher.Hash(dto.Password);

        var user = await userRepository.CreateAsync(new(
            dto.Email,
            hashedPassword,
            dto.FirstName,
            dto.LastName,
            dto.IsActive,
            dto.TenantId
        ), ct);

        return UserMapper.ToResponseDto(user);
    }
}
