# MathQuest.Infrastructure

Clean Architecture의 Infrastructure 레이어입니다. 영속성(EF Core), ASP.NET Core Identity, 시드/마이그레이션, 레포지토리 구현 등을 제공합니다.

## 주요 역할
- EF Core DbContext 구성 및 SQL Server 프로바이더 사용
- ASP.NET Core Identity(사용자/역할) 스토어 제공
- 도메인 리포지토리 구현(Login/Registration/User 등)
- 마이그레이션/시드 실행 유틸리티(호스트 확장)
- HealthChecks(EF) 연동

## 의존성
- .NET 8
- Microsoft.EntityFrameworkCore, .SqlServer, .Tools
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- 상위 참조: `MathQuest.Application`

## 폴더 구조 (예시)
```
MathQuest.Infrastructure/
├─ DependencyInjection/
│  └─ InfrastructureServiceCollectionExtensions.cs   # AddInfrastructure(connection)
├─ Extensions/
│  └─ HostExtensions.cs                              # host.MigrateAndSeedInfrastructureAsync()
├─ Identity/
│  └─ AppUser.cs                                     # Identity 사용자 엔티티
├─ Persistence/
│  └─ ApplicationDbContext.cs                        # EF Core DbContext
├─ Repositories/
│  ├─ LoginLogRepository.cs
│  └─ RegistrationLogRepository.cs
├─ Seed/
│  ├─ IInfrastructureSeeder.cs
│  └─ InfrastructureSeeder.cs                        # Roles/User(Admin) 시드
└─ README.md
```

## DbContext / 프로바이더
- SQL Server 사용을 전제합니다.
- 날짜/시간 컬럼은 `datetimeoffset(7)` 권장(도메인/앱은 `DateTimeOffset` 사용).

## 마이그레이션
CLI
```
dotnet ef migrations add <Name> \
  --project src/MathQuest.Infrastructure \
  --startup-project src/MathQuest.Web

dotnet ef database update \
  --project src/MathQuest.Infrastructure \
  --startup-project src/MathQuest.Web
```
Package Manager Console
- Default project: MathQuest.Infrastructure
- Startup project: MathQuest.Web (또는 Tool)
```
Add-Migration <Name>
Update-Database
```

## 시드(Seed)
- 중앙 시드: `Seed/InfrastructureSeeder` (역할 및 관리자 계정)
- 호스트 확장: `Extensions/HostExtensions` 의
  `await host.MigrateAndSeedInfrastructureAsync()` 호출로
  마이그레이션(또는 EnsureCreated) + 시드를 한 번에 수행합니다.
- 관리자 시드 값은 호스트(appsettings)에서 읽습니다.
```
"Seed": {
  "Admin": { "Email": "admin@local.test", "Password": "Admin#12345", "Role": "SuperAdmin" }
}
```

## DI 등록
- 상위(Web/Tool)에서:
```csharp
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection"));
```
- 필요 시 EF HealthChecks:
```csharp
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();
```

## 레포지토리 구현 가이드
- 조회는 기본 `AsNoTracking()` 사용(읽기 전용 성능)
- 다중 컬렉션 Include가 많을 때는 `AsSplitQuery()` 고려
- enum.ToString()은 SQL 번역이 제한됨 → 그룹핑/집계는 enum 기준으로 DB 처리 후 메모리에서 문자열 변환

## 시간 정책(DateTimeOffset)
- 도메인/애플리케이션은 `DateTimeOffset(UTC)` 사용
- Db 컬럼은 `datetimeoffset` 매핑 권장
- UI에서만 지역 시간대로 변환

## 주의 사항
- 마이그레이션/시드는 배포 파이프라인에서 한 번만 실행되도록 제어(환경 변수/설정 토글)
- Web/Tool은 같은 DB를 사용해도 인증 쿠키/데이터 보호는 서로 분리 운영(Web/Tool 호스트 설정)
