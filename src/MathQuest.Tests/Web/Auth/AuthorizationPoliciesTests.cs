extern alias WebApp;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MathQuest.Tests.Web.Auth;

public class AuthorizationPoliciesTests : IClassFixture<WebApplicationFactory<WebApp::Program>>
{
    private readonly WebApplicationFactory<WebApp::Program> _factory;
    public AuthorizationPoliciesTests(WebApplicationFactory<WebApp::Program> factory)
    {
        _factory = factory;
    }

    private static ClaimsPrincipal PrincipalWithRoles(params string[] roles)
    {
        var id = new ClaimsIdentity("Test");
        foreach (var r in roles) id.AddClaim(new Claim(ClaimTypes.Role, r));
        return new ClaimsPrincipal(id);
    }

    [Theory]
    [InlineData("ModeratorOrAbove", new[] { "Moderator" }, true)]
    [InlineData("ModeratorOrAbove", new[] { "User" }, false)]
    [InlineData("AdminOrAbove", new[] { "Admin" }, true)]
    [InlineData("AdminOrAbove", new[] { "Moderator" }, false)]
    [InlineData("SuperAdminOnly", new[] { "SuperAdmin" }, true)]
    [InlineData("SuperAdminOnly", new[] { "Admin" }, false)]
    public async Task Policies_Work_As_Expected(string policy, string[] roles, bool expected)
    {
        using var scope = _factory.Services.CreateScope();
        var auth = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        var user = PrincipalWithRoles(roles);
        var result = await auth.AuthorizeAsync(user, policy);
        Assert.Equal(expected, result.Succeeded);
    }
}