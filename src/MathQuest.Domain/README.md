# MathQuest.Domain

Clean Architecture의 Domain 레이어입니다. 비즈니스 규칙과 불변조건을 표현하는 순수 C# 코드만 포함하며, 어떤 프레임워크(UI/웹/EF/DI)나 DB에도 의존하지 않습니다.

## 목표
- 도메인 개념(엔터티, 값 객체, 열거형, 예외)으로 규칙을 명확히 모델링
- 정적 팩토리/타입으로 불변조건(invariants) 강제(잘못된 상태 생성 방지)
- 상위 레이어(Application/Infrastructure/Web/Tool)와 느슨한 결합 유지

## 설계 원칙
- 순수성: UI/EF 특성(Attribute), Http/호스팅 종속 금지
- 생성 책임: 정적 팩토리(Success/Failure 등)로 유효 상태만 생성
- 시간 정책: 저장은 UTC 기준(표시는 상위 레이어 책임)
- 용어 일관: Ubiquitous Language를 코드에 반영

## 폴더 구조
```
MathQuest.Domain/
├─ Entities/                      # 엔터티(예: RegistrationLog, LoginLog)
├─ Enums/                         # 열거형/확장
│  ├─ AdminLevel.cs
│  ├─ AdminLevelExtensions.cs
│  ├─ LoginFailureReason.cs
│  └─ RegistrationFailureReason.cs
├─ Exceptions/
│  └─ DomainException.cs
└─ ValueObjects/
   └─ Email.cs
```

## 핵심 타입

### 값 객체(Value Objects)
- Email: 공백 트리밍, 정규식 유효성 검사, 소문자 정규화. 불변 레코드로 동등성(값 기준) 보장.

예시
```csharp
using MathQuest.Domain.ValueObjects;

var email = Email.Create(" User@Example.com "); // "user@example.com"
Console.WriteLine(email.Value);                 // user@example.com
```

### 열거형(Enums)
- AdminLevel: SuperAdmin(0), Admin(1), Operator(2), Viewer(3) — 숫자가 작을수록 상위 권한
- LoginFailureReason: Success, InvalidPassword, UserNotFound, EmailNotConfirmed, UserLockedOut, TwoFactorRequired, UserNotActive, UnknownError
- RegistrationFailureReason: EmailAlreadyExists, WeakPassword, InvalidEmail, Unknown

확장 메서드
```csharp
using MathQuest.Domain.Enums;

AdminLevel level = AdminLevel.Operator;
string role = level.ToRoleName();                 // "Operator"
bool can = level.IsAtLeast(AdminLevel.Viewer);    # true (Operator ≥ Viewer)
```

### 엔터티(Entities)
- RegistrationLog / LoginLog: 성공/실패 정적 팩토리 제공(상태 조합 오류 방지), AttemptedAt=UTC

개념 예시
```csharp
using MathQuest.Domain.Entities;
using MathQuest.Domain.Enums;

var regOk = RegistrationLog.Success(
    userId: "U123",
    email: "user@example.com",
    name: "User",
    ip: "127.0.0.1",
    userAgent: "UA",
    referrer: "https://ref",
    source: "web");

var regFail = RegistrationLog.Failure(
    email: "dup@example.com",
    name: "User2",
    failure: RegistrationFailureReason.EmailAlreadyExists,
    ip: "127.0.0.1",
    userAgent: null,
    referrer: null,
    source: "web");
```

## 영속성 추상화(Repository 인터페이스)
- IUserRepository: 사용자 조회/존재 확인/추가/갱신
- ILoginLogRepository: 사용자별 로그인 로그 조회, 성공 카운트, 최초·최종 성공 시각
- IRegistrationLogRepository: 기간/이메일별 조회, 성공 카운트, 실패 사유 집계

Application/Infrastructure 레이어가 이 인터페이스를 구현/사용하며, 도메인은 구현 디테일을 알지 않습니다.

## 상호작용(상위 레이어와의 역할)
- Application: 도메인 서비스 orchestration, 트랜잭션 경계 관리
- Infrastructure: Repository 구현(EF Core 등), DB 매핑/마이그레이션
- Web/Tool: 인증/인가 정책에서 AdminLevel 기반 Role 활용, 로그 기록 시 Domain 엔터티 생성
