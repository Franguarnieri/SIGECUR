using Sigecur.Api.Application.Users.DTOs;
using Sigecur.Api.Application.Users.UseCases;

namespace Sigecur.Api.Application.Auth.UseCases;

public sealed class GetMeUseCase(FindUserByIdUseCase findUserByIdUseCase)
{
    public async Task<UserResponseDto> ExecuteAsync(Guid userId, CancellationToken ct = default)
        => await findUserByIdUseCase.ExecuteAsync(userId, ct);
}
