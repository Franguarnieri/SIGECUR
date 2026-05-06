using System.Security.Cryptography;
using System.Text;

namespace Sigecur.Api.Application.Common.Utils;

/// <summary>
/// SHA-256 hash sin salt para tokens opacos (UUID de alta entropía).
/// Vive en Application porque es consumido por use cases (no tiene deps externas).
/// </summary>
public static class TokenHasher
{
    public static string Hash(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
