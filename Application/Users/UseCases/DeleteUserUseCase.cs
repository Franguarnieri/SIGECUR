using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Domain.Exceptions;

namespace Sigecur.Api.Application.Users.UseCases;

public sealed class DeleteUserUseCase(IUserRepository userRepository)
{
    public async Task ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var existing = await userRepository.FindByIdAsync(id, ct);

        if (existing is null || existing.IsDeleted())
            throw new UserNotFoundException(id.ToString());

        await userRepository.SoftDeleteAsync(id, ct);
    }
}
