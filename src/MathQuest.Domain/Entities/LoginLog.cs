using MathQuest.Domain.Entities.Base;
using MathQuest.Domain.Enums;

namespace MathQuest.Domain.Entities;

public class LoginLog : Entity<int>
{
    private LoginLog() { }

    public string UserId { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public bool IsSuccess { get; private set; }
    public LoginFailureReason? FailureReason { get; private set; }
    public string IpAddress { get; private set; } = string.Empty;
    public string? UserAgent { get; private set; }
    public DateTimeOffset AttemptedAt { get; private set; }

    public static LoginLog Success(string userId, string email, string ip, string? userAgent)
        => new()
        {
            UserId = userId,
            Email = email,
            IsSuccess = true,
            FailureReason = null,
            IpAddress = ip,
            UserAgent = userAgent,
            AttemptedAt = DateTimeOffset.UtcNow
        };

    public static LoginLog Failure(string userId, string email, LoginFailureReason failure, string ip, string? userAgent)
        => new()
        {
            UserId = userId,
            Email = email,
            IsSuccess = false,
            FailureReason = failure,
            IpAddress = ip,
            UserAgent = userAgent,
            AttemptedAt = DateTimeOffset.UtcNow
        };
}