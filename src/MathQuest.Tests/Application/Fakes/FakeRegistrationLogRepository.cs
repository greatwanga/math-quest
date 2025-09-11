using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;

namespace MathQuest.Tests.Application.Fakes;

public class FakeRegistrationLogRepository : IRegistrationLogRepository
{
    private readonly List<RegistrationLog> _logs = new();

    public IReadOnlyList<RegistrationLog> Items => _logs;

    public Task AddAsync(RegistrationLog log, CancellationToken ct = default)
    {
        var nextId = _logs.Count == 0 ? 1 : _logs.Max(l => l.Id) + 1;
        typeof(RegistrationLog).GetProperty(nameof(RegistrationLog.Id))!
            .SetValue(log, nextId);
        _logs.Add(log);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<RegistrationLog>> GetRangeAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        IEnumerable<RegistrationLog> q = _logs;
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue) q = q.Where(log => log.AttemptedAt <= end.Value);
        return Task.FromResult<IReadOnlyList<RegistrationLog>>(q.ToList());
    }

    public Task<IReadOnlyList<RegistrationLog>> GetByEmailAsync(string email, CancellationToken ct = default)
        => Task.FromResult<IReadOnlyList<RegistrationLog>>(
            _logs.Where(l => l.Email == email).ToList());

    public Task<int> GetSuccessCountAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        IEnumerable<RegistrationLog> q = _logs.Where(log => log.IsSuccess);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue) q = q.Where(log => log.AttemptedAt <= end.Value);
        return Task.FromResult(q.Count());
    }

    public Task<IDictionary<string, int>> GetFailureCountsAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        IEnumerable<RegistrationLog> q = _logs.Where(log => !log.IsSuccess);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue) q = q.Where(log => log.AttemptedAt <= end.Value);
        var dict = q.GroupBy(log => log.FailureReason?.ToString() ?? "Unknown")
                    .ToDictionary(g => g.Key, g => g.Count());
        return Task.FromResult<IDictionary<string,int>>(dict);
    }
}