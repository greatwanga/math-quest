using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Repositories;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using MathQuest.Application.Interfaces;
using MathQuest.Infrastructure.Seed;

namespace MathQuest.Infrastructure.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string? connectionString)
    {
        services.AddDbContext<ApplicationDbContext>(opt =>
            opt.UseSqlServer(connectionString));

        services
            .AddIdentityCore<AppUser>(o =>
            {
                o.User.RequireUniqueEmail = true;
                o.Password.RequiredLength = 8;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddScoped<ILoginLogRepository, LoginLogRepository>();
        services.AddScoped<IRegistrationLogRepository, RegistrationLogRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddSingleton<IDateTimeProvider, SystemDateTimeProvider>();

        // Seeder
        services.AddScoped<IInfrastructureSeeder, InfrastructureSeeder>();
        return services;
    }
}