using MathQuest.Application.Services;
using MathQuest.Tests.Application.Fakes;
using Xunit;

namespace MathQuest.Tests.Application.Services;

public class UserApplicationServiceTests
{
    [Fact]
    public async Task RegisterAsync_NormalizesEmailAndStores()
    {
        var repo = new FakeUserRepository();
        var svc = new UserApplicationService(repo);

        var user = await svc.RegisterAsync("U1", "User@Example.COM", "Name", "placeholder");

        Assert.Equal("user@example.com", user.Email);
        var loaded = await repo.GetByIdAsync("U1");
        Assert.NotNull(loaded);
        Assert.Equal("user@example.com", loaded!.Email);
    }

    [Fact]
    public async Task EmailExistsAsync_ReturnsTrueAfterRegister()
    {
        var repo = new FakeUserRepository();
        var svc = new UserApplicationService(repo);

        await svc.RegisterAsync("U2", "a@b.com", null, "pw");
        Assert.True(await svc.EmailExistsAsync("a@b.com"));
    }

    [Fact]
    public async Task ConfirmEmailAsync_SetsConfirmed()
    {
        var repo = new FakeUserRepository();
        var svc = new UserApplicationService(repo);
        var user = await svc.RegisterAsync("U3", "c@d.com", null, "pw");

        await svc.ConfirmEmailAsync(user.Id);

        var updated = await repo.GetByIdAsync(user.Id);
        Assert.NotNull(updated);
        Assert.True(updated!.EmailConfirmedAt.HasValue);
    }

    [Fact]
    public async Task DeactivateAsync_DisablesLogin()
    {
        var repo = new FakeUserRepository();
        var svc = new UserApplicationService(repo);
        var user = await svc.RegisterAsync("U4", "u4@test.com", null, "pw");
        await svc.ConfirmEmailAsync(user.Id);

        await svc.DeactivateAsync(user.Id);

        var updated = await repo.GetByIdAsync(user.Id);
        Assert.NotNull(updated);
        Assert.False(updated!.IsActive);
    }
}