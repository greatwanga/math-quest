using MathQuest.Domain.Enums;
using Xunit;

namespace MathQuest.Tests.Domain.Enums;

public class EnumValueStabilityTests
{
    [Fact]
    public void AdminLevel_ValueStability()
    {
        Assert.Equal(0, (int)AdminLevel.SuperAdmin);
        Assert.Equal(1, (int)AdminLevel.Admin);
        Assert.Equal(2, (int)AdminLevel.Operator);
        Assert.Equal(3, (int)AdminLevel.Viewer);
    }

    [Fact]
    public void LoginFailureReason_ValueStability()
    {
        Assert.Equal(0,  (int)LoginFailureReason.Success);
        Assert.Equal(1,  (int)LoginFailureReason.InvalidPassword);
        Assert.Equal(2,  (int)LoginFailureReason.UserNotFound);
        Assert.Equal(3,  (int)LoginFailureReason.EmailNotConfirmed);
        Assert.Equal(4,  (int)LoginFailureReason.UserLockedOut);
        Assert.Equal(5,  (int)LoginFailureReason.TwoFactorRequired);
        Assert.Equal(6,  (int)LoginFailureReason.UserNotActive);
        Assert.Equal(99, (int)LoginFailureReason.UnknownError);
    }

    [Fact]
    public void RegistrationFailureReason_ValueStability()
    {
        Assert.Equal(1,  (int)RegistrationFailureReason.EmailAlreadyExists);
        Assert.Equal(2,  (int)RegistrationFailureReason.WeakPassword);
        Assert.Equal(3,  (int)RegistrationFailureReason.InvalidEmail);
        Assert.Equal(99, (int)RegistrationFailureReason.Unknown);
    }

    [Fact]
    public void AdminLevel_ToRoleName_Mapping_Stable()
    {
        Assert.Equal("SuperAdmin", AdminLevel.SuperAdmin.ToRoleName());
        Assert.Equal("Admin",      AdminLevel.Admin.ToRoleName());
        Assert.Equal("Operator",   AdminLevel.Operator.ToRoleName());
        Assert.Equal("Viewer",     AdminLevel.Viewer.ToRoleName());
    }
}