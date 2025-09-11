using MathQuest.Application.Interfaces;

namespace MathQuest.Tests.Application.Fakes;

public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow { get; set; }
    public DateTimeOffset NowKst => UtcNow.ToOffset(TimeSpan.FromHours(9));

    public FakeDateTimeProvider(DateTimeOffset utcNow) => UtcNow = utcNow;

    // 기본 생성자 추가: 현재 UTC로 초기화
    public FakeDateTimeProvider() : this(DateTimeOffset.UtcNow) { }
}