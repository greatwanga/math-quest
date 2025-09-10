# MathQuest.Application

Clean Architecture의 Application 레이어입니다. 도메인 규칙을 활용해 유스케이스를 조합하고 트랜잭션/경계(입·출력 포트)를 관리합니다. 외부(웹/인프라)와 도메인 사이의 얇은 서비스 계층으로 동작합니다.

## 목표
- 도메인 모델을 사용해 유스케이스를 구현(Orchestration)
- 트랜잭션 경계/권한/검증/시간/로깅 등 애플리케이션 정책 적용
- 인터페이스(포트)로 외부 의존을 추상화하고, 인프라에 구현을 위임

## 의존성
- 참조: `MathQuest.Domain`
- 비참조: Web/Infrastructure/DB/Framework 구현 세부사항

## 폴더 구조
```
MathQuest.Application/
├─ Interfaces/                     # 애플리케이션 포트(추상화)
│  └─ IDateTimeProvider.cs         # 시간 정책(UTC/KST) 제공
├─ Services/                       # 유스케이스 서비스
│  └─ LoginLogApplicationService.cs
├─ DependencyInjection/            # AddApplication DI 확장(선택)
└─ README.md
```

## 핵심 인터페이스
- `IDateTimeProvider`
  - `DateTimeOffset UtcNow` : 항상 UTC 기준 현재 시간
  - `DateTimeOffset NowKst` : KST(+09:00) 기준 현재 시간
  - 테스트/재현성 확보를 위해 구현을 주입(Fake/System)

예시 (테스트용 Fake)
```csharp
public sealed class FakeDateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow { get; set; }
    public DateTimeOffset NowKst => UtcNow.ToOffset(TimeSpan.FromHours(9));
}
```

## 서비스 예시: 로그인 로그 기록
- 목적: 로그인 성공/실패를 도메인 엔터티로 기록하고 저장소에 위임
- 책임: 실패 사유 기본값 처리, 시간 주입 사용, 입력 검증(간략)

개념 코드
```csharp
public sealed class LoginLogApplicationService
{
    private readonly ILoginLogRepository _repo;
    private readonly IDateTimeProvider _clock;

    public LoginLogApplicationService(ILoginLogRepository repo, IDateTimeProvider clock)
    {
        _repo = repo;
        _clock = clock;
    }

    public Task WriteAsync(
        string userId,
        string email,
        bool success,
        LoginFailureReason? failure,
        string ip,
        string? userAgent,
        CancellationToken ct = default)
    {
        var reason = success ? null : failure ?? LoginFailureReason.UnknownError;
        var log = LoginLog.Create(
            userId: userId,
            email: email,
            success: success,
            failureReason: reason,
            ipAddress: ip,
            userAgent: userAgent,
            attemptedAt: _clock.UtcNow); // DateTimeOffset 사용

        return _repo.AddAsync(log, ct);
    }
}
```

## DI 등록
애플리케이션 레이어는 보통 DI 확장을 통해 상위(웹/호스트)에서 등록합니다.
```csharp
public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // 예: MediatR / Validators / Services 등록 등
        services.AddScoped<LoginLogApplicationService>();
        return services;
    }
}
```

## 시간 정책(DateTimeOffset)
- 저장/로직은 `DateTimeOffset`(UTC) 사용을 권장
- 표시(UI)에서만 지역 시간대로 변환
- 테스트에서는 Fake로 고정 시간을 주입해 재현성 확보

## 코딩 규칙
- 유스케이스 중심의 작은 서비스로 구성
- 외부 IO/프레임워크 호출은 인터페이스 뒤로 숨기기
- 예외/결과는 도메인/애플리케이션 모델로 반환(프레임워크 타입 노출 지양)
