extern alias ToolApp;

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace MathQuest.Tests.Tool.Auth;

public class AuthorizationPoliciesTests : IClassFixture<WebApplicationFactory<ToolApp::Program>>
{
    private readonly WebApplicationFactory<ToolApp::Program> _factory;
    public AuthorizationPoliciesTests(WebApplicationFactory<ToolApp::Program> factory)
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
    [InlineData("OperatorOrAbove", new[] { "Operator" }, true)]
    [InlineData("OperatorOrAbove", new[] { "Viewer" },   false)]
    [InlineData("AdminOrAbove",    new[] { "Admin" },    true)]
    [InlineData("AdminOrAbove",    new[] { "Operator" }, false)]
    [InlineData("SuperAdminOnly",  new[] { "SuperAdmin"},true)]
    [InlineData("SuperAdminOnly",  new[] { "Admin" },    false)]
    public async Task Policies_Work_As_Expected(string policy, string[] roles, bool expected)
    {
        using var scope = _factory.Services.CreateScope();
        var auth = scope.ServiceProvider.GetRequiredService<IAuthorizationService>();
        var user = PrincipalWithRoles(roles);
        var result = await auth.AuthorizeAsync(user, policy);
        Assert.Equal(expected, result.Succeeded);
    }
}