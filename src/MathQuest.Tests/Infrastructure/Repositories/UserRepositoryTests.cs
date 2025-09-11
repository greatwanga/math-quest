using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Domain.Entities;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Infrastructure.Repositories;
using MathQuest.Tests.TestSupport;

namespace MathQuest.Tests.Infrastructure.Repositories;

public class UserRepositoryTests
{
    private static async Task<(ServiceProvider sp, SqlServerTestDatabase db)> BuildProviderAsync()
    {
        var db = new SqlServerTestDatabase();
        await db.CreateAsync();

        var services = new ServiceCollection();
        services.AddLogging();

        services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(db.ConnectionString));

        services.AddIdentityCore<AppUser>(o =>
        {
            o.User.RequireUniqueEmail = true;
            o.Password.RequiredLength = 4;
            o.Password.RequireDigit = false;
            o.Password.RequireLowercase = false;
            o.Password.RequireUppercase = false;
            o.Password.RequireNonAlphanumeric = false;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();

        services.AddDataProtection().UseEphemeralDataProtectionProvider();

        services.AddScoped<IUserRepository, UserRepository>();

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
    public async Task AddAsync_PersistsUser()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IUserRepository>();
            var user = User.Create("U100", "user100@test.com", "User100");

            var saved = await repo.AddAsync(user);
            Assert.Equal("user100@test.com", saved.Email);

            var loaded = await repo.GetByIdAsync("U100");
            Assert.NotNull(loaded);
            Assert.Equal("user100@test.com", loaded!.Email);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsTrue()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IUserRepository>();
            await repo.AddAsync(User.Create("U200", "exists@test.com", "Exists"));

            var exists = await repo.EmailExistsAsync("exists@test.com");
            Assert.True(exists);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task UpdateAsync_ReflectsStateChanges()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IUserRepository>();
            var u = await repo.AddAsync(User.Create("U300", "u300@test.com", "U300"));

            u.Deactivate();
            await repo.UpdateAsync(u);

            var loaded = await repo.GetByIdAsync("U300");
            Assert.NotNull(loaded);
            Assert.False(loaded!.IsActive);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }

    [Fact]
    public async Task ConfirmEmail_SetsFlag()
    {
        var (sp, db) = await BuildProviderAsync();
        try
        {
            var repo = sp.GetRequiredService<IUserRepository>();
            var u = await repo.AddAsync(User.Create("U400", "u400@test.com", "U400"));
            u.ConfirmEmail();
            await repo.UpdateAsync(u);

            var loaded = await repo.GetByEmailAsync("u400@test.com");
            Assert.NotNull(loaded);
            Assert.True(loaded!.EmailConfirmedAt.HasValue);
        }
        finally
        {
            sp.Dispose();
            await db.DisposeAsync();
        }
    }
}