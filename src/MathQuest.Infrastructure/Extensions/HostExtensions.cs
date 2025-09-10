using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MathQuest.Infrastructure.Extensions;

public static class HostExtensions
{
    public static async Task MigrateAndSeedInfrastructureAsync(this IHost host, CancellationToken ct = default)
    {
        using var scope = host.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        // 마이그레이션 있으면 적용
        var pending = await db.Database.GetPendingMigrationsAsync(ct);
        if (pending.Any())
            await db.Database.MigrateAsync(ct);
        else
            await db.Database.EnsureCreatedAsync(ct); // 개발 초기 편의 (운영에선 Migrate 권장)

        var seeder = scope.ServiceProvider.GetRequiredService<IInfrastructureSeeder>();
        await seeder.SeedAsync(ct);
    }
}