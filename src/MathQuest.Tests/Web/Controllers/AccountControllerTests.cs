using System.Net;

using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using MathQuest.Domain.Enums;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Tests.Web.Infrastructure;

namespace MathQuest.Tests.Web.Controllers;

public class AccountControllerTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public AccountControllerTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false
    });

    [Fact]
    public async Task Register_CreatesUser_And_RegistrationLog()
    {
        var client = CreateClient();

        var form = new Dictionary<string, string>
        {
            ["Email"] = "reg1@test.com",
            ["Name"] = "User1",
            ["Password"] = "Test#1234",
            ["ConfirmPassword"] = "Test#1234"
        };
        var resp = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var regLog = await db.RegistrationLogs.FirstOrDefaultAsync(l => l.Email == "reg1@test.com");
        Assert.NotNull(regLog);
        Assert.True(regLog!.IsSuccess);
    }

    [Fact]
    public async Task Login_Failure_WritesFailureLog()
    {
        // 먼저 사용자 생성
        using (var scope = _factory.Services.CreateScope())
        {
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser
            {
                UserName = "loginfail@test.com",
                Email = "loginfail@test.com",
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow
            };
            var result = await userMgr.CreateAsync(user, "Correct#1234");
            Assert.True(result.Succeeded);
        }

        var client = CreateClient();
        var form = new Dictionary<string, string>
        {
            ["Email"] = "loginfail@test.com",
            ["Password"] = "WrongPass#1",
            ["RememberMe"] = "false"
        };
        var resp = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode); // 실패 시 다시 View 반환

        using var scope2 = _factory.Services.CreateScope();
        var db2 = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var log = await db2.LoginLogs
            .OrderByDescending(l => l.AttemptedAt)
            .FirstOrDefaultAsync(l => l.Email == "loginfail@test.com");
        Assert.NotNull(log);
        Assert.False(log!.IsSuccess);
        Assert.Equal(LoginFailureReason.InvalidPassword, log.FailureReason);
    }

    [Fact]
    public async Task Login_Success_SetsLastLogin_And_WritesSuccessLog()
    {
        string userId;
        using (var scope = _factory.Services.CreateScope())
        {
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser
            {
                UserName = "loginsuccess@test.com",
                Email = "loginsuccess@test.com",
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow
            };
            var result = await userMgr.CreateAsync(user, "Login#1234");
            Assert.True(result.Succeeded);
            userId = user.Id;
        }

        var client = CreateClient();
        var form = new Dictionary<string, string>
        {
            ["Email"] = "loginsuccess@test.com",
            ["Password"] = "Login#1234",
            ["RememberMe"] = "false"
        };
        var resp = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);

        using var scope2 = _factory.Services.CreateScope();
        var userMgr2 = scope2.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var userReloaded = await userMgr2.FindByIdAsync(userId);
        Assert.NotNull(userReloaded);
        Assert.NotNull(userReloaded!.LastLoginAt);

        var db = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var log = await db.LoginLogs
            .OrderByDescending(l => l.AttemptedAt)
            .FirstOrDefaultAsync(l => l.Email == "loginsuccess@test.com");
        Assert.NotNull(log);
        Assert.True(log!.IsSuccess);
    }

    [Fact]
    public async Task Logout_Redirects()
    {
        // 로그인 사용자 준비
        using (var scope = _factory.Services.CreateScope())
        {
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser
            {
                UserName = "logout@test.com",
                Email = "logout@test.com",
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow
            };
            var result = await userMgr.CreateAsync(user, "Logout#1234");
            Assert.True(result.Succeeded);
        }

        var client = CreateClient();
        // 로그인
        var loginForm = new Dictionary<string, string>
        {
            ["Email"] = "logout@test.com",
            ["Password"] = "Logout#1234",
            ["RememberMe"] = "false"
        };
        var loginResp = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(loginForm));
        Assert.Equal(HttpStatusCode.Redirect, loginResp.StatusCode);

        // 로그아웃
        var logoutResp = await client.PostAsync("/Account/Logout", new FormUrlEncodedContent(new Dictionary<string,string>()));
        Assert.Equal(HttpStatusCode.Redirect, logoutResp.StatusCode);
    }
}