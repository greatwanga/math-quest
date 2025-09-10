using Microsoft.Extensions.DependencyInjection;

using MathQuest.Application.Services;

namespace MathQuest.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<LoginLogApplicationService>();
        services.AddScoped<RegistrationLogApplicationService>();
        services.AddScoped<UserApplicationService>();
        return services;
    }
}