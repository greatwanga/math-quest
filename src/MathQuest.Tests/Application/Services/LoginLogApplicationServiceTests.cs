using MathQuest.Application.Services;
using MathQuest.Domain.Enums;
using MathQuest.Tests.Application.Fakes;
using Xunit;

namespace MathQuest.Tests.Application.Services;

public class LoginLogApplicationServiceTests
{
    [Fact]
    public async Task WriteAsync_Success_LogStored()
    {
        var repo = new FakeLoginLogRepository();
        var clock = new FakeDateTimeProvider();
        var svc = new LoginLogApplicationService(repo, clock);

        await svc.WriteAsync("user1", "user1@test.com", true, null, "127.0.0.1", "agent");

        Assert.Single(repo.Items);
        var log = repo.Items[0];
        Assert.True(log.IsSuccess);
        Assert.Null(log.FailureReason);
    }

    [Fact]
    public async Task WriteAsync_Failure_NullReason_BecomesUnknown()
    {
        var repo = new FakeLoginLogRepository();
        var clock = new FakeDateTimeProvider();
        var svc = new LoginLogApplicationService(repo, clock);

        await svc.WriteAsync("user2", "user2@test.com", false, null, "ip", null);

        var log = repo.Items.Single();
        Assert.False(log.IsSuccess);
        Assert.Equal(LoginFailureReason.UnknownError, log.FailureReason);
    }

    [Fact]
    public async Task WriteAsync_Failure_ReasonPreserved()
    {
        var repo = new FakeLoginLogRepository();
        var clock = new FakeDateTimeProvider();
        var svc = new LoginLogApplicationService(repo, clock);

        await svc.WriteAsync("user3", "x@test.com", false, LoginFailureReason.InvalidPassword, "ip", null);

        var log = repo.Items.Single();
        Assert.Equal(LoginFailureReason.InvalidPassword, log.FailureReason);
    }
}