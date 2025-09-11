using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Domain.Entities;
using MathQuest.Domain.Enums;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Repositories;
using MathQuest.Tests.TestSupport;

namespace MathQuest.Tests.Infrastructure.Repositories;

public class RegistrationLogRepositoryTests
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

        services.AddScoped<IRegistrationLogRepository, RegistrationLogRepository>();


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
    public async Task AddAsync_StoresSuccess()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IRegistrationLogRepository>();

            var success = RegistrationLog.Success("U1", "u1@test.com", "User", "ip", "ua", "ref", "src");
            await repo.AddAsync(success);

            var all = await repo.GetRangeAsync();
            Assert.Single(all);
            Assert.True(all[0].IsSuccess);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task AddAsync_StoresFailure()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IRegistrationLogRepository>();

            var fail = RegistrationLog.Failure("u2@test.com", "User2", RegistrationFailureReason.EmailAlreadyExists, "ip", null, null, null);
            await repo.AddAsync(fail);

            var byEmail = await repo.GetByEmailAsync("u2@test.com");
            Assert.Single(byEmail);
            Assert.False(byEmail[0].IsSuccess);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task GetFailureCountsAsync_GroupsByReason()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IRegistrationLogRepository>();

            await repo.AddAsync(RegistrationLog.Failure("a@test.com", null, RegistrationFailureReason.EmailAlreadyExists, "ip", null, null, null));
            await repo.AddAsync(RegistrationLog.Failure("b@test.com", null, RegistrationFailureReason.EmailAlreadyExists, "ip", null, null, null));
            await repo.AddAsync(RegistrationLog.Failure("c@test.com", null, RegistrationFailureReason.WeakPassword, "ip", null, null, null));

            var dict = await repo.GetFailureCountsAsync();
            Assert.Equal(2, dict.Count);
            Assert.Equal(2, dict[RegistrationFailureReason.EmailAlreadyExists.ToString()]);
            Assert.Equal(1, dict[RegistrationFailureReason.WeakPassword.ToString()]);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task GetSuccessCountAsync_FiltersOnlySuccess()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IRegistrationLogRepository>();

            await repo.AddAsync(RegistrationLog.Success("U", "s1@test.com", null, "ip", null, null, null));
            await repo.AddAsync(RegistrationLog.Success("U", "s2@test.com", null, "ip", null, null, null));
            await repo.AddAsync(RegistrationLog.Failure("f@test.com", null, RegistrationFailureReason.InvalidEmail, "ip", null, null, null));

            var count = await repo.GetSuccessCountAsync();
            Assert.Equal(2, count);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }
}