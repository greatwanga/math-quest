using MathQuest.Domain.Entities;
using MathQuest.Domain.Enums;
using Xunit;

namespace MathQuest.Tests.Domain.Entities;

public class RegistrationLogTests
{
    [Fact]
    public void Success_Factory_PopulatesFields()
    {
        var log = RegistrationLog.Success("user1", "u1@example.com", "Name", "ip", "ua", "ref", "ad");
        Assert.True(log.IsSuccess);
        Assert.Null(log.FailureReason);
        Assert.Equal("user1", log.UserId);
        Assert.Equal("u1@example.com", log.Email);
        Assert.Equal("Name", log.Name);
    }

    [Fact]
    public void Failure_Factory_SetsFailureReason()
    {
        var log = RegistrationLog.Failure("u2@example.com", "Name2", RegistrationFailureReason.EmailAlreadyExists, "ip", null, null, null);
        Assert.False(log.IsSuccess);
        Assert.Equal(RegistrationFailureReason.EmailAlreadyExists, log.FailureReason);
        Assert.Null(log.UserId);
    }
}