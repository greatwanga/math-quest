using MathQuest.Domain.Entities;

namespace MathQuest.Domain.Interfaces.Repositories;

public interface ILoginLogRepository
{
    Task AddAsync(LoginLog log, CancellationToken ct = default);

    Task<IReadOnlyList<LoginLog>> GetByUserAsync(
        string userId,
        DateTimeOffset? start = null,
        DateTimeOffset? end = null,
        CancellationToken ct = default);

    Task<int> GetSuccessCountAsync(string userId, CancellationToken ct = default);

    Task<DateTimeOffset?> GetFirstSuccessAsync(string userId, CancellationToken ct = default);

    Task<DateTimeOffset?> GetLastSuccessAsync(string userId, CancellationToken ct = default);
}