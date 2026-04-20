namespace Sigecur.Api.Application.Common.Settings;

public sealed class JwtSettings
{
    public const string Section = "Jwt";

    public string AccessSecret { get; init; } = string.Empty;
    public string RefreshSecret { get; init; } = string.Empty;
    public int AccessExpirationMinutes { get; init; } = 15;
    public int RefreshExpirationDays { get; init; } = 7;

    public TimeSpan AccessExpiration => TimeSpan.FromMinutes(AccessExpirationMinutes);
    public TimeSpan RefreshExpiration => TimeSpan.FromDays(RefreshExpirationDays);
}

public sealed class SecuritySettings
{
    public const string Section = "Security";
    public int BcryptWorkFactor { get; init; } = 12;
}
