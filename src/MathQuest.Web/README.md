# MathQuest.Web

ASP.NET Core MVC(Web) 호스트입니다. Application/Infrastructure를 사용해 UI, 인증/인가, 캐싱/레이트리밋, 헬스체크 등을 구성합니다.

## 핵심 구성(Program.cs)
- MVC: `AddControllersWithViews()`
- DI: `AddApplication()`, `AddInfrastructure(DefaultConnection)`
- Identity 옵션(개발 환경 완화): `appsettings.Development.json`의 `Identity` 섹션 바인딩
- 인증/인가
  - Cookie 스킴: `IdentityConstants.ApplicationScheme`
  - Cookie 이름: `.MathQuest.Web.Auth`
  - 로그인/권한없음 경로: `/Account/Login`, `/Account/AccessDenied`
  - SlidingExpiration: `true`
  - 정책: `OperatorOrAbove`, `AdminOrAbove`, `SuperAdminOnly` (역할 기반)
- Anti-forgery: 쿠키 이름 `.MathQuest.Web.AntiForgery`, 헤더 `X-CSRF-TOKEN`
- DataProtection: `ApplicationName = "MathQuest.Web"`(Tool과 분리 운영)
- Output Caching: `AddOutputCache()/UseOutputCache()`
- Health Checks: `AddHealthChecks().AddDbContextCheck<ApplicationDbContext>()`, 엔드포인트 `/health`
- Rate Limiting: Fixed window("auth": 1분 20회), Concurrency("export": 동시 2)
  - 거부 응답: 429 + `Retry-After`
- 마이그레이션/시드 토글: `RunMigrations` 값이 `true`일 때 `MigrateAndSeedInfrastructureAsync()` 실행

## 구성 파일(appsettings)
필수 키
```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=MathQuest;..."
  },
  "RunMigrations": false
}
```
개발 환경(옵션, Identity 완화)
```jsonc
{
  "Identity": {
    "SignIn": { "RequireConfirmedAccount": false },
    "Password": {
      "RequireDigit": false,
      "RequireLowercase": false,
      "RequireUppercase": false,
      "RequireNonAlphanumeric": false,
      "RequiredLength": 4
    },
    "Lockout": {
      "DefaultLockoutTimeSpan": "00:02:00",
      "MaxFailedAccessAttempts": 10,
      "AllowedForNewUsers": true
    }
  }
}
```

## 레이트 리미터 적용
미들웨어만으로는 제한이 동작하지 않습니다. 대상 액션/컨트롤러에 특성을 추가하세요.
```csharp
using Microsoft.AspNetCore.RateLimiting;

[EnableRateLimiting("auth")] // 로그인/회원가입 시도 제한
public IActionResult Login(...) { ... }
```
동시성 제한 예시
```csharp
[EnableRateLimiting("export")]
public async Task<IActionResult> Export() { ... }
```

## 라우팅
- 기본: `{controller=Home}/{action=Index}/{id?}`

## 헬스체크
- 엔드포인트: `GET /health`
- 패키지 필요: `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`

## 테스트 친화
- `public partial class Program` 노출(WebApplicationFactory 사용)

## 참고
- Web/Tool은 같은 DB를 사용하지만 인증/토큰은 분리(DataProtection AppName, Cookie 이름 분리)
- 마이그레이션/시드는 한 호스트 또는 배포 파이프라인에서만 수행하도록 토글 관리
