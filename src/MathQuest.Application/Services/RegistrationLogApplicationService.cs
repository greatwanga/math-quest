using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Domain.Enums;
using MathQuest.Domain.Entities;

namespace MathQuest.Application.Services;

public class RegistrationLogApplicationService
{
    private readonly IRegistrationLogRepository _repo;

    public RegistrationLogApplicationService(IRegistrationLogRepository repo)
    {
        _repo = repo;
    }

    public async Task WriteSuccessAsync(
        string userId,
        string email,
        string? name,
        string ip,
        string? userAgent,
        string? referrer,
        string? source,
        CancellationToken ct = default)
    {
        var log = RegistrationLog.Success(userId, email, name, ip, userAgent, referrer, source);
        await _repo.AddAsync(log, ct);
    }

    public async Task WriteFailureAsync(
        string email,
        string? name,
        RegistrationFailureReason reason,
        string ip,
        string? userAgent,
        string? referrer,
        string? source,
        CancellationToken ct = default)
    {
        var log = RegistrationLog.Failure(email, name, reason, ip, userAgent, referrer, source);
        await _repo.AddAsync(log, ct);
    }
}