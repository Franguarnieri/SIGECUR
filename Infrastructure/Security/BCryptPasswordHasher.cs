using Microsoft.Extensions.Options;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Application.Common.Settings;

namespace Sigecur.Api.Infrastructure.Security;

public sealed class BCryptPasswordHasher(IOptions<SecuritySettings> options) : IPasswordHasher
{
    private readonly int _workFactor = options.Value.BcryptWorkFactor;

    public string Hash(string password)
        => BCrypt.Net.BCrypt.HashPassword(password, _workFactor);

    public bool Verify(string password, string hash)
        => BCrypt.Net.BCrypt.Verify(password, hash);
}
