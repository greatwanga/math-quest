using MathQuest.Application.Services;
using MathQuest.Domain.Enums;
using MathQuest.Tests.Application.Fakes;
using Xunit;

namespace MathQuest.Tests.Application.Services;

public class RegistrationLogApplicationServiceTests
{
    [Fact]
    public async Task WriteSuccessAsync_StoresSuccessLog()
    {
        var repo = new FakeRegistrationLogRepository();
        var svc = new RegistrationLogApplicationService(repo);

        await svc.WriteSuccessAsync("user1", "user1@test.com", "Name", "ip", "ua", "ref", "ad");

        Assert.Single(repo.Items);
        var log = repo.Items[0];
        Assert.True(log.IsSuccess);
        Assert.Null(log.FailureReason);
        Assert.Equal("user1", log.UserId);
    }

    [Fact]
    public async Task WriteFailureAsync_StoresFailureLog()
    {
        var repo = new FakeRegistrationLogRepository();
        var svc = new RegistrationLogApplicationService(repo);

        await svc.WriteFailureAsync("user2@test.com", "N2", RegistrationFailureReason.EmailAlreadyExists, "ip", null, null, null);

        var log = repo.Items.Single();
        Assert.False(log.IsSuccess);
        Assert.Equal(RegistrationFailureReason.EmailAlreadyExists, log.FailureReason);
        Assert.Null(log.UserId);
    }
}