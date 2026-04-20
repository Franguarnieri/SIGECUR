using Microsoft.Extensions.DependencyInjection;
using Sigecur.Api.Application.Common.Interfaces;
using Sigecur.Api.Infrastructure.Persistence.Repositories;
using Sigecur.Api.Infrastructure.Security;

namespace Sigecur.Api.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        // Security
        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();

        return services;
    }
}
