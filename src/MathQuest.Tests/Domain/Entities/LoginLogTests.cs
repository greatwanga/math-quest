using MathQuest.Domain.Entities;
using MathQuest.Domain.Enums;
using Xunit;

namespace MathQuest.Tests.Domain.Entities;

public class LoginLogTests
{
    [Fact]
    public void Success_Factory_SetsFields()
    {
        var before = DateTimeOffset.UtcNow.AddSeconds(-2);
        var log = LoginLog.Success("user1", "u1@example.com", "127.0.0.1", "agent");
        var after = DateTimeOffset.UtcNow.AddSeconds(2);

        Assert.Equal("user1", log.UserId);
        Assert.True(log.IsSuccess);
        Assert.Null(log.FailureReason);
        Assert.Equal("127.0.0.1", log.IpAddress);
        Assert.InRange(log.AttemptedAt, before, after);
    }

    [Fact]
    public void Failure_Factory_SetsFailureReason()
    {
        var log = LoginLog.Failure("user2", "u2@example.com", LoginFailureReason.InvalidPassword, "ip", null);
        Assert.False(log.IsSuccess);
        Assert.Equal(LoginFailureReason.InvalidPassword, log.FailureReason);
    }
}