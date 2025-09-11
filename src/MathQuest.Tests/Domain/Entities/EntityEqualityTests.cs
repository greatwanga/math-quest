using MathQuest.Domain.Entities;
using Xunit;

namespace MathQuest.Tests.Domain.Entities;

public class EntityEqualityTests
{
    [Fact]
    public void SameId_AreEqual()
    {
        var a = User.Create("EQ-1", "e1@example.com");
        var b = User.Create("EQ-1", "e1@example.com");
        Assert.True(a == b);
        Assert.Equal(a, b);
    }

    [Fact]
    public void DifferentId_NotEqual()
    {
        var a = User.Create("EQ-2", "e2@example.com");
        var b = User.Create("EQ-3", "e2@example.com");
        Assert.True(a != b);
    }
}