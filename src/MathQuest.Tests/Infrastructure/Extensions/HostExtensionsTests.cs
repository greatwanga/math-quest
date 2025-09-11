using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MathQuest.Infrastructure.Extensions;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Seed;
using MathQuest.Tests.TestSupport; // SQL Server 테스트 DB 헬퍼
using Xunit;

namespace MathQuest.Tests.Infrastructure.Extensions;

public class HostExtensionsTests
{
    private sealed class FakeSeeder : IInfrastructureSeeder
    {
        public bool Called { get; private set; }
        public Task SeedAsync(CancellationToken ct = default) { Called = true; return Task.CompletedTask; }
    }

    [Fact]
    public async Task MigrateAndSeedInfrastructureAsync_CreatesDb_And_CallsSeeder()
    {
        await using var db = new SqlServerTestDatabase(); // LocalDB/지정 서버 사용 가능
        await db.CreateAsync();

        var builder = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(db.ConnectionString));
                services.AddDataProtection().UseEphemeralDataProtectionProvider();
                services.AddIdentityCore<AppUser>()
                    .AddRoles<IdentityRole>()
                    .AddEntityFrameworkStores<ApplicationDbContext>()
                    .AddSignInManager()
                    .AddDefaultTokenProviders();
                services.AddSingleton<IInfrastructureSeeder, FakeSeeder>();
            });

        using var host = builder.Build();

        // HostExtensions가 마이그레이션/EnsureCreated + 시드를 수행
        await host.MigrateAndSeedInfrastructureAsync();

        var seeder = host.Services.GetRequiredService<IInfrastructureSeeder>() as FakeSeeder;
        Assert.True(seeder!.Called);
    }
}