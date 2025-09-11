using MathQuest.Domain.ValueObjects;
using Xunit;

namespace MathQuest.Tests.Domain.ValueObjects;

public class EmailTests
{
    [Theory]
    [InlineData("User@Example.com", "user@example.com")]
    [InlineData("  spaced@Example.COM  ", "spaced@example.com")]
    public void Create_ValidEmail_Normalizes(string raw, string expected)
    {
        var email = Email.Create(raw);
        Assert.Equal(expected, email.Value);
        Assert.Equal(expected, email.ToString());
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalid")]
    [InlineData("no-at-symbol.com")]
    [InlineData("a@b")]
    [InlineData("@nouser.com")]
    [InlineData("user@")]
    public void Create_Invalid_Throws(string raw)
    {
        Assert.Throws<ArgumentException>(() => Email.Create(raw));
    }

    [Fact]
    public void Equality_ByValue()
    {
        var a = Email.Create("test@example.com");
        var b = Email.Create("TEST@example.com");
        Assert.Equal(a, b);
        Assert.True(a == b);
    }
}