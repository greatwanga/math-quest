# MathQuest.Tool

ASP.NET Core MVC 기반의 운영/관리용 호스트입니다. Web과 같은 DB를 사용하지만 인증/쿠키/토큰은 완전히 분리되어 독립 로그인으로 동작합니다.

## 핵심 구성(Program.cs)
- MVC + 기본 권한 필터
  - 전역 AuthorizeFilter: 인증 + 역할(Moderator/Admin/SuperAdmin) 필수
  - 공개 페이지는 `[AllowAnonymous]`로 명시 해제
- DI: `AddApplication()`, `AddInfrastructure(DefaultConnection)`
- 인증/인가 (쿠키 분리)
  - Cookie 스킴: `IdentityConstants.ApplicationScheme`
  - Cookie 이름: `.MathQuest.Tool.Auth`
  - 만료: 30분, `SlidingExpiration = false`(유휴 타임아웃 엄격 적용)
  - 경로: Login `/Account/Login`, AccessDenied `/Account/AccessDenied`
- Anti-forgery: 쿠키 `.MathQuest.Tool.AntiForgery`, 헤더 `X-CSRF-TOKEN`
- DataProtection: `ApplicationName = "MathQuest.Tool"` (Web과 분리)
- Health Checks: `AddDbContextCheck<ApplicationDbContext>()`, 엔드포인트 `/health`
- Rate Limiting
  - Fixed window 정책 `auth`: 1분 10회(로그인/등록 시도 제한)
  - Concurrency 정책 `export`: 동시 1건(예: 대용량 작업 보호)
  - 전역 거부 응답: 429 + `Retry-After`
- 마이그레이션/시드 토글
  - 설정 `RunMigrations`가 `true`일 때 `MigrateAndSeedInfrastructureAsync()` 실행

## appsettings 예시
```jsonc
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=MathQuest;..."
  },
  "RunMigrations": false,
  "Identity": {
    // Development에서만 바인딩(선택)
    "Password": { "RequiredLength": 4, "RequireDigit": false, "RequireUppercase": false, "RequireLowercase": false, "RequireNonAlphanumeric": false }
  }
}
```

## 계정(예시)
- 컨트롤러: `AccountController`
  - `[AllowAnonymous]`로 GET/POST Login, Register 공개
  - POST 액션에 `[ValidateAntiForgeryToken]` + `[EnableRateLimiting("auth")]`
  - 성공/실패 로그인/가입 로그는 Application 서비스로 기록

테스트에서 Anti-forgery 토큰 전송 예시
```txt
1) GET /Account/Login 으로 폼 로드 → __RequestVerificationToken hidden 값 추출
2) 같은 HttpClient로 POST 시 __RequestVerificationToken 폼 필드 포함
```

## 권한/정책
- 전역 권한 필터 외에 필요 시 정책 사용
  - `OperatorOrAbove`: Operator/Admin/SuperAdmin
  - `AdminOrAbove`: Admin/SuperAdmin
  - `SuperAdminOnly`: SuperAdmin
- 컨트롤러/액션에 `[Authorize(Policy="AdminOrAbove")]` 등으로 적용

## 레이트 리미터 적용
- 미들웨어만으로는 제한이 동작하지 않으므로 대상 액션에 특성을 추가합니다.
```csharp
[EnableRateLimiting("auth")] // 로그인/등록 시도 제한
public async Task<IActionResult> Login(...) { ... }

[EnableRateLimiting("export")] // 동시성 제한 필요 작업
public async Task<IActionResult> Export() { ... }
```

## 헬스체크
- 엔드포인트: `GET /health`
- 패키지: `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`

## 운영 유의사항
- Web과 로그인/토큰/쿠키는 완전 분리(쿠키 이름, DataProtection AppName 분리)
- 마이그레이션/시드는 한 호스트나 배포 파이프라인에서만 실행하도록 토글 관리
- 시간 정책은 `DateTimeOffset(UTC)` 사용, UI에서만 타임존 변환

## 테스트 친화 구성
- `public partial class Program` 노출(WebApplicationFactory 사용)
