using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.Mappers;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Application.Users.UseCases;

public sealed class FindUserByIdUseCase(IUserRepository userRepository)
{
    public async Task<UserResponseDto> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var user = await userRepository.FindByIdAsync(id, ct);

        if (user is null || user.IsDeleted())
            throw new UserNotFoundException(id.ToString());

        return UserMapper.ToResponseDto(user);
    }
}
