using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using MathQuest.Domain.Enums;
using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Repositories;
using MathQuest.Tests.TestSupport;

namespace MathQuest.Tests.Infrastructure.Repositories;

public class LoginLogRepositoryTests
{
    private static async Task<(ServiceProvider sp, SqlServerTestDatabase db)> BuildProviderAsync()
    {
        var db = new SqlServerTestDatabase();
        await db.CreateAsync();

        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(db.ConnectionString));

        services.AddIdentityCore<AppUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddDataProtection().UseEphemeralDataProtectionProvider();

        services.AddScoped<ILoginLogRepository, LoginLogRepository>();

        var sp = services.BuildServiceProvider();

        using (var scope = sp.CreateScope())
        {
            var ctx = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var pending = await ctx.Database.GetPendingMigrationsAsync();
            if (pending.Any()) await ctx.Database.MigrateAsync();
            else await ctx.Database.EnsureCreatedAsync();
        }

        return (sp, db);
    }

    [Fact]
    public async Task AddAsync_Persisted()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<ILoginLogRepository>();

            var log1 = LoginLog.Success("U1", "u1@test.com", "127.0.0.1", "agent");
            var log2 = LoginLog.Failure("U1", "u1@test.com", LoginFailureReason.InvalidPassword, "127.0.0.1", null);

            await repo.AddAsync(log1);
            await repo.AddAsync(log2);

            var list = await repo.GetByUserAsync("U1");
            Assert.Equal(2, list.Count);
            Assert.Contains(list, l => l.IsSuccess);
            Assert.Contains(list, l => !l.IsSuccess && l.FailureReason == LoginFailureReason.InvalidPassword);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task GetSuccessCountAsync_ReturnsOnlySuccess()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<ILoginLogRepository>();

            await repo.AddAsync(LoginLog.Success("U2", "x@test.com", "ip", null));
            await repo.AddAsync(LoginLog.Failure("U2", "x@test.com", LoginFailureReason.InvalidPassword, "ip", null));

            var count = await repo.GetSuccessCountAsync("U2");
            Assert.Equal(1, count);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task FirstAndLastSuccessAsync_Work()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<ILoginLogRepository>();

            await repo.AddAsync(LoginLog.Success("U3", "a@test.com", "ip", null));
            await Task.Delay(10);
            await repo.AddAsync(LoginLog.Success("U3", "a@test.com", "ip", null));

            var first = await repo.GetFirstSuccessAsync("U3");
            var last = await repo.GetLastSuccessAsync("U3");

            Assert.NotNull(first);
            Assert.NotNull(last);
            Assert.True(first <= last);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }
}