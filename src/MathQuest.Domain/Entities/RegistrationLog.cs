using MathQuest.Domain.Entities.Base;
using MathQuest.Domain.Enums;

namespace MathQuest.Domain.Entities;

public class RegistrationLog : Entity<int>
{
    private RegistrationLog() { }

    public string? UserId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string? Name { get; private set; }
    public bool IsSuccess { get; private set; }
    public RegistrationFailureReason? FailureReason { get; private set; }
    public string IpAddress { get; private set; } = string.Empty;
    public string? UserAgent { get; private set; }
    public string? ReferrerUrl { get; private set; }
    public string? Source { get; private set; }
    public DateTimeOffset AttemptedAt { get; private set; }

    public static RegistrationLog Success(string userId, string email, string? name, string ip, string? userAgent, string? referrer, string? source)
        => new()
        {
            UserId = userId,
            Email = email,
            Name = name,
            IsSuccess = true,
            FailureReason = null,
            IpAddress = ip,
            UserAgent = userAgent,
            ReferrerUrl = referrer,
            Source = source,
            AttemptedAt = DateTimeOffset.UtcNow
        };

    public static RegistrationLog Failure(string email, string? name, RegistrationFailureReason failure, string ip, string? userAgent, string? referrer, string? source)
        => new()
        {
            UserId = null,
            Email = email,
            Name = name,
            IsSuccess = false,
            FailureReason = failure,
            IpAddress = ip,
            UserAgent = userAgent,
            ReferrerUrl = referrer,
            Source = source,
            AttemptedAt = DateTimeOffset.UtcNow
        };
}