using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Domain.Enums;
using MathQuest.Domain.Entities;
using MathQuest.Application.Interfaces;

namespace MathQuest.Application.Services;

public class LoginLogApplicationService
{
    private readonly ILoginLogRepository _logs;
    private readonly IDateTimeProvider _clock;

    public LoginLogApplicationService(ILoginLogRepository logs, IDateTimeProvider clock)
    {
        _logs = logs;
        _clock = clock;
    }

    public async Task WriteAsync(
        string userId,
        string email,
        bool success,
        LoginFailureReason? failureReason,
        string ip,
        string? userAgent,
        CancellationToken ct = default)
    {
        LoginLog log = success
            ? LoginLog.Success(userId, email, ip, userAgent)
            : LoginLog.Failure(userId, email, failureReason ?? LoginFailureReason.UnknownError, ip, userAgent);

        // 팩토리 내부가 UtcNow 사용 중 → 별도 변경 필요 시 DateTimeProvider 적용 리팩토링 가능
        await _logs.AddAsync(log, ct);
    }

    public Task<int> GetSuccessCountAsync(string userId, CancellationToken ct = default)
        => _logs.GetSuccessCountAsync(userId, ct);

    public Task<DateTimeOffset?> GetFirstSuccessAsync(string userId, CancellationToken ct = default)
        => _logs.GetFirstSuccessAsync(userId, ct);

    public Task<DateTimeOffset?> GetLastSuccessAsync(string userId, CancellationToken ct = default)
        => _logs.GetLastSuccessAsync(userId, ct);

    public Task<IReadOnlyList<LoginLog>> GetByUserAsync(string userId, DateTimeOffset? startUtc = null, DateTimeOffset? endUtc = null, CancellationToken ct = default)
        => _logs.GetByUserAsync(userId, startUtc, endUtc, ct);
}