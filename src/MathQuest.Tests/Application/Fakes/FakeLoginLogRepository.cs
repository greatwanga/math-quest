using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;

namespace MathQuest.Tests.Application.Fakes;

public class FakeLoginLogRepository : ILoginLogRepository
{
    private readonly List<LoginLog> _logs = new();

    public IReadOnlyList<LoginLog> Items => _logs;

    public Task AddAsync(LoginLog log, CancellationToken ct = default)
    {
        // Id 자동 증가 시뮬레이션
        var nextId = _logs.Count == 0 ? 1 : _logs.Max(l => l.Id) + 1;
        typeof(LoginLog).GetProperty(nameof(LoginLog.Id))!
            .SetValue(log, nextId);
        _logs.Add(log);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<LoginLog>> GetByUserAsync(string userId, DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        IEnumerable<LoginLog> q = _logs.Where(log => log.UserId == userId);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue) q = q.Where(log => log.AttemptedAt <= end.Value);
        return Task.FromResult<IReadOnlyList<LoginLog>>(q.ToList());
    }

    public Task<int> GetSuccessCountAsync(string userId, CancellationToken ct = default)
        => Task.FromResult(_logs.Count(log => log.UserId == userId && log.IsSuccess));

    public Task<DateTimeOffset?> GetFirstSuccessAsync(string userId, CancellationToken ct = default)
        => Task.FromResult(_logs.Where(log => log.UserId == userId && log.IsSuccess)
            .OrderBy(log => log.AttemptedAt)
            .Select(log => (DateTimeOffset?)log.AttemptedAt)
            .FirstOrDefault());

    public Task<DateTimeOffset?> GetLastSuccessAsync(string userId, CancellationToken ct = default)
        => Task.FromResult(_logs.Where(log => log.UserId == userId && log.IsSuccess)
            .OrderByDescending(log => log.AttemptedAt)
            .Select(log => (DateTimeOffset?)log.AttemptedAt)
            .FirstOrDefault());
}