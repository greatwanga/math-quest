using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MathQuest.Domain.Enums;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Seed;
using Xunit;
using System;           // 추가
using System.Linq;      // 추가
using MathQuest.Tests.TestSupport;

namespace MathQuest.Tests.Infrastructure.Seed;

public class InfrastructureSeederTests
{
    [Fact]
    public async Task SeedAsync_CreatesRoles_And_AdminUser()
    {
        await using var db = new SqlServerTestDatabase(); // 또는 서버/계정 지정
        await db.CreateAsync();

        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(db.ConnectionString));
        services.AddDataProtection().UseEphemeralDataProtectionProvider();
        services.AddIdentityCore<AppUser>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 4;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        // IConfiguration 시드 설정
        var cfg = new Dictionary<string, string?> {
            ["Seed:Admin:Email"] = "admin@test.local",
            ["Seed:Admin:Password"] = "Admin#1234",
            ["Seed:Admin:Role"] = "SuperAdmin"
        };
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(cfg)
            .Build();
        services.AddSingleton(configuration);

        services.AddScoped<IInfrastructureSeeder, InfrastructureSeeder>();

        var sp = services.BuildServiceProvider();
        try
        {
            // 마이그레이션 적용
            using (var scope = sp.CreateScope())
            {
                var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await ctx.Database.MigrateAsync();
            }

            using var scope2 = sp.CreateScope();
            var seeder = scope2.ServiceProvider.GetRequiredService<IInfrastructureSeeder>();
            await seeder.SeedAsync();

            var roleMgr = scope2.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var r in Enum.GetNames(typeof(AdminLevel)).Concat(new[] { "User" }).Distinct())
                Assert.True(await roleMgr.RoleExistsAsync(r));

            var userMgr = scope2.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var admin = await userMgr.FindByEmailAsync("admin@test.local");
            Assert.NotNull(admin);
            Assert.True(await userMgr.IsInRoleAsync(admin!, "SuperAdmin"));
        }
        finally
        {
            await db.DisposeAsync();
            (sp as IDisposable)?.Dispose();
        }
    }
}