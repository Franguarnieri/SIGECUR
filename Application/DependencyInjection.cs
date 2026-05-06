using Microsoft.Extensions.DependencyInjection;
using Sigecur.Api.Application.Auth.UseCases;
using Sigecur.Api.Application.Users.UseCases;

namespace Sigecur.Api.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Users use cases
        services.AddScoped<CreateUserUseCase>();
        services.AddScoped<FindAllUsersUseCase>();
        services.AddScoped<FindUserByIdUseCase>();
        services.AddScoped<FindUserByEmailUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<DeleteUserUseCase>();

        // Auth use cases
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RegisterUseCase>();
        services.AddScoped<RefreshTokenUseCase>();
        services.AddScoped<LogoutUseCase>();
        services.AddScoped<GetMeUseCase>();

        return services;
    }
}
