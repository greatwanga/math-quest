# MathQuest.Tests

`.NET 8` 기준의 단위/통합 테스트 프로젝트입니다. Clean Architecture 레이어별로 테스트를 구성하며, 통합 테스트는 SQL Server(LocalDB 등)를 사용해 실제 쿼리 번역 차이를 제거합니다.

## 테스트 분류
- Domain
  - `EnumValueStabilityTests`: 도메인 enum 값 고정 및 매핑 안정성 검증
- Application
  - `LoginLogApplicationServiceTests`: 실패 사유 기본값 처리, 시간 주입(Fake 시계)
- Infrastructure
  - 레포지토리: `LoginLogRepositoryTests`, `RegistrationLogRepositoryTests`, `UserRepositoryTests`
  - 시더/확장: `InfrastructureSeederTests`, `HostExtensionsTests`
- Web / Tool
  - 권한 정책: `AuthorizationPoliciesTests`(Web/Tool 각각)
  - 옵션 바인딩: `IdentityOptionsBindingTests`(Web)
  - 컨트롤러 통합: `Tool/Controllers/AccountControllerTests`

## SQL Server 기반 테스트
테스트는 Sqlite/InMemory 대신 SQL Server를 사용합니다.
- 공용 헬퍼: `TestSupport/SqlServerTestDatabase`
  - 매 테스트(또는 픽스처)마다 임시 DB를 생성/마이그레이션/삭제
- 전제 조건: Windows(LocalDB) 또는 접근 가능한 SQL Server 인스턴스

### DB 헬퍼 사용 예
```csharp
await using var db = new SqlServerTestDatabase();
await db.CreateAsync();
await db.ApplyMigrationsAsync();
// db.ConnectionString으로 UseSqlServer 구성
```

## Web/Tool 호스트 통합 테스트
- `Web/Infrastructure/TestWebApplicationFactory`
- `Tool/Infrastructure/TestToolApplicationFactory`
  - 공통: 개발 환경으로 강제, `ApplicationDbContext`를 UseSqlServer(...)로 교체
  - DB 초기화: 픽스처 초기화에서 마이그레이션 적용

### Program 충돌(두 프로젝트 모두 Program 존재) 해결
테스트 csproj에서 프로젝트 참조에 별칭을 지정하고, 테스트 파일에서 `extern alias`를 사용합니다.

csproj 예시(발췌):
```xml
<ProjectReference Include="..\MathQuest.Web\MathQuest.Web.csproj" Aliases="WebApp" />
<ProjectReference Include="..\MathQuest.Tool\MathQuest.Tool.csproj" Aliases="ToolApp" />
```
테스트 파일 상단:
```csharp
extern alias WebApp;   // 또는 ToolApp
public class TestWebApplicationFactory : WebApplicationFactory<WebApp::Program> { ... }
```

## Anti-forgery 토큰 처리(통합 테스트)
`[ValidateAntiForgeryToken]`이 적용된 POST 액션은 토큰 없으면 400을 반환합니다. 테스트에서는 먼저 GET으로 폼을 열어 `__RequestVerificationToken` 값을 추출한 뒤 같은 HttpClient로 POST합니다.
```csharp
var resp = await client.GetAsync("/Account/Login");
var html = await resp.Content.ReadAsStringAsync();
var token = Regex.Match(html, "name=\"__RequestVerificationToken\"\\s+type=\"hidden\"\\s+value=\"([^\"]+)\"").Groups[1].Value;
var form = new Dictionary<string,string>{["__RequestVerificationToken"]=token, ["Email"]="...", ["Password"]="..."};
await client.PostAsync("/Account/Login", new FormUrlEncodedContent(form));
```

## 실행 방법
- Test Explorer에서 Run All 또는 CLI:
```bash
dotnet test ./src/MathQuest.Tests
```

## 환경 구성
- SQL Server(LocalDB) 권장. 다른 서버 사용 시 `SqlServerTestDatabase` 생성자에 사용자 연결 문자열을 전달해 DB 생성/삭제를 수행하세요.
- EF 도구/패키지 버전 정렬 권장(예: 8.0.20)

## 팁
- Anti-forgery 헤더 모드(`X-CSRF-TOKEN`)를 사용할 수도 있습니다(앱 설정과 일치 필요).
- Rate Limiter는 미들웨어만으론 동작하지 않습니다. 테스트 대상 액션에 `[EnableRateLimiting("...")]` 특성이 있어야 제한이 적용됩니다(단일 요청 테스트는 보통 영향 없음).
- `AsNoTracking()`을 사용한 조회는 변경 추적 비활성화로 성능 향상. 읽기 전용 쿼리에 권장됩니다.

## 유지보수 가이드
- 마이그레이션 변경 시: 픽스처 초기화(ApplyMigrationsAsync)로 최신 상태 유지
- 도메인 enum 값이 바뀌면 `EnumValueStabilityTests`가 실패합니다 → 의도된 변경인지 검토 후 테스트 업데이트
- Web/Tool 정책명 변경 시: 각 `AuthorizationPoliciesTests`의 인라인 데이터 갱신
