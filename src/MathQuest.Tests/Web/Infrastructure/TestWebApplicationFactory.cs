extern alias WebApp;

using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using MathQuest.Infrastructure.Persistence;
using MathQuest.Tests.TestSupport;

namespace MathQuest.Tests.Web.Infrastructure;

public class TestWebApplicationFactory : WebApplicationFactory<WebApp::Program>, IAsyncLifetime
{
    private SqlServerTestDatabase? _db;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(_db!.ConnectionString));
        });
    }

    public async Task InitializeAsync()
    {
        _db = new SqlServerTestDatabase();      // 필요 시 서버/사용자 연결문자열 전달
        await _db.CreateAsync();
        await _db.ApplyMigrationsAsync();
    }

    public new async Task DisposeAsync()
    {
        if (_db != null) await _db.DisposeAsync();
    }
}