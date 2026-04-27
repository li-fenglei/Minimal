using Minimal.Application.Interfaces;
using Minimal.Application.Services;
using Minimal.Infrastructure.Repositories;

namespace Minimal.Application.DependencyInjection;

public static class UserModule
{
    public static IServiceCollection AddUserModule(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}