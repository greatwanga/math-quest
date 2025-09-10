namespace MathQuest.Application.Interfaces;

public interface IDateTimeProvider
{
    // 항상 UTC
    DateTimeOffset UtcNow { get; }

    // KST(+09:00). KST는 DST가 없어 고정 오프셋 사용 가능
    DateTimeOffset NowKst { get; }
}