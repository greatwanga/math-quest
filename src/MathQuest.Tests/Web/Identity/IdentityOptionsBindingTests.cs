extern alias WebApp;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Hosting;

using Xunit;

namespace MathQuest.Tests.Web.Identity;

public class IdentityOptionsBindingTests : IClassFixture<WebApplicationFactory<WebApp::Program>>
{
    private readonly WebApplicationFactory<WebApp::Program> _factory;
    public IdentityOptionsBindingTests(WebApplicationFactory<WebApp::Program> factory)
    {
        // Development 환경으로 강제
        _factory = factory.WithWebHostBuilder(b => b.UseEnvironment("Development"));
    }

    [Fact]
    public void Development_Binds_PasswordPolicy_From_AppSettings()
    {
        // 호스트 초기화 보장
        using var _ = _factory.CreateClient();

        using var scope = _factory.Services.CreateScope();
        var opts = scope.ServiceProvider.GetRequiredService<IOptions<IdentityOptions>>();
        Assert.Equal(4, opts.Value.Password.RequiredLength);
        Assert.False(opts.Value.Password.RequireDigit);
        Assert.False(opts.Value.Password.RequireUppercase);
        Assert.False(opts.Value.Password.RequireLowercase);
        Assert.False(opts.Value.Password.RequireNonAlphanumeric);
        Assert.False(opts.Value.SignIn.RequireConfirmedAccount);
    }
}