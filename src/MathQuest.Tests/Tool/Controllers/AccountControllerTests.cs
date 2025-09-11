extern alias ToolApp;

using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Xunit;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Persistence;
using MathQuest.Domain.Enums;
using MathQuest.Tests.Tool.Infrastructure;

namespace MathQuest.Tests.Tool.Controllers;

public class AccountControllerTests : IClassFixture<TestToolApplicationFactory>
{
    private readonly TestToolApplicationFactory _factory;

    public AccountControllerTests(TestToolApplicationFactory factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClient() => _factory.CreateClient(new WebApplicationFactoryClientOptions
    {
        AllowAutoRedirect = false,
        HandleCookies = true
    });

    private static async Task<string> GetRequestVerificationTokenAsync(HttpClient client, string getPath)
    {
        var resp = await client.GetAsync(getPath);
        resp.EnsureSuccessStatusCode();
        var html = await resp.Content.ReadAsStringAsync();

        // __RequestVerificationToken hidden input 추출
        var m = Regex.Match(html, "name=\"__RequestVerificationToken\"\\s+type=\"hidden\"\\s+value=\"([^\"]+)\"");
        if (!m.Success) throw new InvalidOperationException("Anti-forgery token not found.");
        return m.Groups[1].Value;
    }

    [Fact]
    public async Task Register_CreatesUser_And_RegistrationLog_WithSource_Tool()
    {
        var client = CreateClient();

        // 토큰 확보
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Register");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "toolreg1@test.com",
            ["Name"] = "ToolUser1",
            ["Password"] = "Test#1234",
            ["ConfirmPassword"] = "Test#1234"
        };
        var resp = await client.PostAsync("/Account/Register", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, resp.StatusCode);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var regLog = await db.RegistrationLogs.AsNoTracking()
            .FirstOrDefaultAsync(l => l.Email == "toolreg1@test.com");
        Assert.NotNull(regLog);
        Assert.True(regLog!.IsSuccess);
        Assert.Equal("tool", regLog.Source);
    }

    [Fact]
    public async Task Login_Failure_WritesFailureLog()
    {
        // 사용자 선행 생성
        using (var scope = _factory.Services.CreateScope())
        {
            var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var user = new AppUser
            {
                UserName = "toollogin@test.com",
                Email = "toollogin@test.com",
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow
            };
            var result = await userMgr.CreateAsync(user, "Correct#1234");
            Assert.True(result.Succeeded);
        }

        var client = CreateClient();

        // 토큰 확보
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Login");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "toollogin@test.com",
            ["Password"] = "WrongPass#1",
            ["RememberMe"] = "false"
        };
        var resp = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, resp.StatusCode); // 실패 시 View 반환

        using var scope2 = _factory.Services.CreateScope();
        var db2 = scope2.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var log = await db2.LoginLogs.AsNoTracking()
            .OrderByDescending(l => l.AttemptedAt)
            .FirstOrDefaultAsync(l => l.Email == "toollogin@test.com");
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
                UserName = "toolloginsuccess@test.com",
                Email = "toolloginsuccess@test.com",
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow
            };
            var result = await userMgr.CreateAsync(user, "Login#1234");
            Assert.True(result.Succeeded);
            userId = user.Id;
        }

        var client = CreateClient();

        // 토큰 확보
        var token = await GetRequestVerificationTokenAsync(client, "/Account/Login");

        var form = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token,
            ["Email"] = "toolloginsuccess@test.com",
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
        var log = await db.LoginLogs.AsNoTracking()
            .OrderByDescending(l => l.AttemptedAt)
            .FirstOrDefaultAsync(l => l.Email == "toolloginsuccess@test.com");
        Assert.NotNull(log);
        Assert.True(log!.IsSuccess);
    }
}