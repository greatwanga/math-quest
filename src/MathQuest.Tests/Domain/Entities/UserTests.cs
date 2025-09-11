using MathQuest.Domain.Entities;
using Xunit;

namespace MathQuest.Tests.Domain.Entities;

public class UserTests
{
    [Fact]
    public void Create_NewUser_IsActive_ByDefault()
    {
        var user = User.Create("id-1", "user@example.com", "User");
        Assert.True(user.IsActive);
        Assert.False(user.CanLogin()); // 이메일 미확인
    }

    [Fact]
    public void ConfirmEmail_EnablesLogin()
    {
        var user = User.Create("id-2", "user2@example.com");
        user.ConfirmEmail();
        Assert.True(user.CanLogin());
    }

    [Fact]
    public void Deactivate_DisablesLogin()
    {
        var user = User.Create("id-3", "a@example.com");
        user.ConfirmEmail();
        user.Deactivate();
        Assert.False(user.CanLogin());
    }

    [Fact]
    public void Reactivate_AllowsLoginAgain()
    {
        var user = User.Create("id-4", "a4@example.com");
        user.ConfirmEmail();
        user.Deactivate();
        user.Activate();
        Assert.True(user.CanLogin());
    }

    [Fact]
    public void ChangeName_UpdatesValue()
    {
        var user = User.Create("id-5", "a5@example.com", "Old");
        user.ChangeName("New");
        Assert.Equal("New", user.Name);
    }
}