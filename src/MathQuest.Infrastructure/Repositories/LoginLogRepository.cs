using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MathQuest.Infrastructure.Repositories;

public class LoginLogRepository : ILoginLogRepository
{
    private readonly ApplicationDbContext _db;
    public LoginLogRepository(ApplicationDbContext db) => _db = db;

    public async Task AddAsync(LoginLog log, CancellationToken ct = default)
    {
        _db.LoginLogs.Add(log);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<LoginLog>> GetByUserAsync(string userId, DateTimeOffset? start = null, DateTimeOffset? end = null, CancellationToken ct = default)
    {
        var q = _db.LoginLogs.AsNoTracking().Where(log => log.UserId == userId);
        if (start.HasValue) q = q.Where(log => log.AttemptedAt >= start.Value);
        if (end.HasValue)   q = q.Where(log => log.AttemptedAt <= end.Value);
        return await q.OrderByDescending(log => log.AttemptedAt).ToListAsync(ct);
    }

    public Task<int> GetSuccessCountAsync(string userId, CancellationToken ct = default)
        => _db.LoginLogs
              .AsNoTracking()
              .CountAsync(log => log.UserId == userId && log.IsSuccess, ct);

    public Task<DateTimeOffset?> GetFirstSuccessAsync(string userId, CancellationToken ct = default)
        => _db.LoginLogs
              .AsNoTracking()
              .Where(log => log.UserId == userId && log.IsSuccess)
              .OrderBy(log => log.AttemptedAt)
              .Select(log => (DateTimeOffset?)log.AttemptedAt)
              .FirstOrDefaultAsync(ct);

    public Task<DateTimeOffset?> GetLastSuccessAsync(string userId, CancellationToken ct = default)
        => _db.LoginLogs
              .AsNoTracking()
              .Where(log => log.UserId == userId && log.IsSuccess)
              .OrderByDescending(log => log.AttemptedAt)
              .Select(log => (DateTimeOffset?)log.AttemptedAt)
              .FirstOrDefaultAsync(ct);
}