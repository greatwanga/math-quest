using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Domain.ValueObjects;

namespace MathQuest.Application.Services;

public class UserApplicationService
{
    private readonly IUserRepository _users;

    public UserApplicationService(IUserRepository users)
    {
        _users = users;
    }

    public async Task<User?> GetByIdAsync(string id, CancellationToken ct = default)
        => await _users.GetByIdAsync(id, ct);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await _users.GetByEmailAsync(email, ct);

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => await _users.EmailExistsAsync(email, ct);

    public async Task<User> RegisterAsync(string id, string email, string? name, string passwordHashPlaceholder, CancellationToken ct = default)
    {
        // passwordHashPlaceholder: Identity 연동 전 단계 (나중에 Identity UserManager로 이동)
        var normalized = Email.Create(email).Value;
        var user = User.Create(id, normalized, name);
        return await _users.AddAsync(user, ct);
    }

    public async Task ConfirmEmailAsync(string userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new InvalidOperationException("User not found");
        user.ConfirmEmail();
        await _users.UpdateAsync(user, ct);
    }

    public async Task DeactivateAsync(string userId, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(userId, ct) ?? throw new InvalidOperationException("User not found");
        user.Deactivate();
        await _users.UpdateAsync(user, ct);
    }
}