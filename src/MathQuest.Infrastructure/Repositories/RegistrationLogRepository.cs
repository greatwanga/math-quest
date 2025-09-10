using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MathQuest.Infrastructure.Repositories;

public class RegistrationLogRepository : IRegistrationLogRepository
{
    private readonly ApplicationDbContext _db;
    public RegistrationLogRepository(ApplicationDbContext db) => _db = db;

    public async Task AddAsync(RegistrationLog log, CancellationToken ct = default)
    {
        _db.RegistrationLogs.Add(log);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<RegistrationLog>> GetRangeAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        var q = _db.RegistrationLogs.AsNoTracking().AsQueryable();
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue)   q = q.Where(log => log.AttemptedAt <= end.Value);
        return await q.OrderByDescending(log => log.AttemptedAt).ToListAsync(ct);
    }

    public async Task<IReadOnlyList<RegistrationLog>> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        return await _db.RegistrationLogs.AsNoTracking()
            .Where(log => log.Email == email)
            .OrderByDescending(log => log.AttemptedAt)
            .ToListAsync(ct);
    }

    public async Task<int> GetSuccessCountAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        var q = _db.RegistrationLogs.AsNoTracking().Where(log => log.IsSuccess);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue)   q = q.Where(log => log.AttemptedAt <= end.Value);
        return await q.CountAsync(ct);
    }

    public async Task<IDictionary<string, int>> GetFailureCountsAsync(DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        var q = _db.RegistrationLogs.AsNoTracking().Where(log => !log.IsSuccess);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue)   q = q.Where(log => log.AttemptedAt <= end.Value);

        var rows = await q
            .GroupBy(log => log.FailureReason)
            .Select(g => new { Key = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        return rows.ToDictionary(
            x => x.Key.HasValue ? x.Key.Value.ToString() : "Unknown",
            x => x.Count);
    }
}