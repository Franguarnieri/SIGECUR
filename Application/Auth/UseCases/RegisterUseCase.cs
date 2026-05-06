using Sigecur.Api.Application.Auth.DTOs;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Users.Mappers;
using Sigecur.Api.Application.Users.UseCases;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Application.Auth.UseCases;

public sealed class RegisterUseCase(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    FindUserByEmailUseCase findUserByEmailUseCase,
    LoginUseCase loginUseCase)
{
    public async Task<AuthResponseDto> ExecuteAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var existing = await findUserByEmailUseCase.ExecuteAsync(dto.Email, ct);
        if (existing is not null)
            throw new UserAlreadyExistsException(dto.Email);

        var hashedPassword = passwordHasher.Hash(dto.Password);

        var user = await userRepository.CreateAsync(new(
            dto.Email,
            hashedPassword,
            dto.FirstName,
            dto.LastName,
            IsActive: true
        ), ct);

        var tokens = await loginUseCase.GenerateAndPersistTokensAsync(user.Id, user.Email, [], ct);

        return new AuthResponseDto(UserMapper.ToResponseDto(user), tokens);
    }
}
