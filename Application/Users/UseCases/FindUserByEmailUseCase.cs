using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Domain.Entities;

namespace Sigecur.Api.Application.Users.UseCases;

/// <summary>
/// Devuelve la entidad de dominio completa (con password hash).
/// Solo debe ser consumido por AuthModule para validación de credenciales.
/// </summary>
public sealed class FindUserByEmailUseCase(IUserRepository userRepository)
{
    public async Task<User?> ExecuteAsync(string email, CancellationToken ct = default)
        => await userRepository.FindByEmailAsync(email.ToLowerInvariant().Trim(), ct);
}
