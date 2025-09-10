using MathQuest.Application.Interfaces;

namespace MathQuest.Infrastructure.Services;

public sealed class SystemDateTimeProvider : IDateTimeProvider
{
    private static readonly TimeSpan KstOffset = TimeSpan.FromHours(9);

    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    public DateTimeOffset NowKst => DateTimeOffset.UtcNow.ToOffset(KstOffset);
}