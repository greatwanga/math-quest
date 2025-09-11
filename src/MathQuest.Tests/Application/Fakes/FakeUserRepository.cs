using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;

namespace MathQuest.Tests.Application.Fakes;

public class FakeUserRepository : IUserRepository
{
    private readonly Dictionary<string, User> _users = new();

    public Task<User?> GetByIdAsync(string id, CancellationToken ct = default)
        => Task.FromResult(_users.TryGetValue(id, out var u) ? u : null);

    public Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult(_users.Values.FirstOrDefault(u => u.Email == email));

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
        => Task.FromResult(_users.Values.Any(u => u.Email == email));

    public Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        _users[user.Id] = user;
        return Task.FromResult(user);
    }

    public Task UpdateAsync(User user, CancellationToken ct = default)
    {
        _users[user.Id] = user;
        return Task.CompletedTask;
    }
}