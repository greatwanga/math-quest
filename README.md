# MathQuest

Clean Architecture 기반의 .NET 8 솔루션입니다. 웹 프론트(Web)와 운영용 툴(Tool), 응용 서비스(Application), 인프라스트럭처(Infra), 도메인(Domain), 테스트(Tests)로 구성됩니다.

## 솔루션 구조
- src/MathQuest.Web: 최종 사용자용 ASP.NET Core MVC 호스트
- src/MathQuest.Tool: 운영/관리용 ASP.NET Core MVC 호스트(독립 로그인)
- src/MathQuest.Application: 유스케이스/서비스, 포트(Interfaces)
- src/MathQuest.Infrastructure: EF Core/Identity, DbContext, 리포지토리, 시드/마이그레이션
- src/MathQuest.Domain: 엔터티/값객체/열거형 등 순수 도메인 레이어
- src/MathQuest.Tests: 단위/통합 테스트(.NET 8)

## 핵심 특징
- 인증/인가: Cookie 인증 + 역할 정책
  - 역할: SuperAdmin, Admin, Operator, Viewer
  - 정책: OperatorOrAbove, AdminOrAbove, SuperAdminOnly
- 보안/플랫폼: Anti-forgery, DataProtection, Rate Limiting, Output Caching, Health Checks
- 시간 정책: DateTimeOffset(UTC) 저장, 표시 시 지역 변환
- DB: SQL Server + EF Core, 마이그레이션/시드 중앙화(Infra)

## 요구 사항
- .NET SDK 8.x
- SQL Server(LocalDB/개발 인스턴스 또는 컨테이너)

## 빠른 시작
1) 연결 문자열 설정
- Web/Tool의 appsettings.Development.json 또는 사용자 시크릿에 DefaultConnection을 설정합니다.

2) 마이그레이션/시드
- Infra 프로젝트 기준으로 적용(Startup: Web 또는 Tool)
```
dotnet ef database update \
  --project src/MathQuest.Infrastructure \
  --startup-project src/MathQuest.Web
```
- 앱 시작 시 자동 적용을 원하면 Web/Tool의 설정에 `"RunMigrations": true` 추가
- 관리자 시드 값은 호스트(appsettings)의 Seed 섹션 사용
```
"Seed": { "Admin": { "Email": "admin@local.test", "Password": "Admin#12345", "Role": "SuperAdmin" } }
```

3) 실행
- Web: 최종 사용자용 사이트 (쿠키: .MathQuest.Web.Auth)
- Tool: 운영/관리용 사이트 (쿠키: .MathQuest.Tool.Auth)
- 두 호스트는 같은 DB를 사용하지만 로그인/토큰은 분리(DataProtection AppName, 쿠키 이름 분리)

## Program.cs 주요 구성
- AddApplication(), AddInfrastructure(DefaultConnection)
- 인증/인가: Cookie + 역할 정책(Operator/Admin/SuperAdmin)
- Anti-forgery: 쿠키 이름/헤더 지정(X-CSRF-TOKEN)
- DataProtection: Web/Tool 각각 ApplicationName 분리
- Output Cache, HealthChecks(/health), Rate Limiter(auth, export)

## 테스트
- 실행: `dotnet test src/MathQuest.Tests`
- 통합 테스트는 SQL Server를 사용하여 번역 차이를 제거
  - 임시 DB 헬퍼로 매 테스트 DB 생성/적용/삭제
  - Web/Tool Program 충돌은 프로젝트 참조 별칭 + `extern alias`로 해결
- Anti-forgery가 적용된 POST 테스트는 먼저 GET으로 `__RequestVerificationToken`을 획득 후 제출

## 개발 규칙
- 도메인: 외부 프레임워크 비의존, 불변조건은 팩토리/타입으로 강제
- 시간: DateTimeOffset(UTC) 사용, 저장/비즈니스 로직에서 일관 유지
- EF: 읽기 전용 조회는 AsNoTracking(), 다중 컬렉션 Include는 AsSplitQuery 검토

## 문제 해결
- EF 도구/패키지 버전 경고: 도구(dotnet-ef)와 패키지를 동일한 패치(예: 8.0.20)로 정렬
- 마이그레이션 롤백: `dotnet ef database update <PrevMigration>` / `dotnet ef migrations remove`

## 라이선스
- MIT License © 2025 MathQuest Contributors