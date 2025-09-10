namespace MathQuest.Domain.Enums;

/// <summary>
/// 로그인 실패(또는 결과) 사유. 성공은 Success로 표현.
/// 저장은 정수(enum)로 하며 UI/로그 집계 시 문자열로 표시.
/// </summary>
public enum LoginFailureReason
{
    /// <summary>로그인 성공</summary>
    Success = 0,

    /// <summary>비밀번호 불일치</summary>
    InvalidPassword = 1,

    /// <summary>사용자를 찾을 수 없음</summary>
    UserNotFound = 2,

    /// <summary>이메일 미확인으로 로그인 불가</summary>
    EmailNotConfirmed = 3,

    /// <summary>잠금 상태</summary>
    UserLockedOut = 4,

    /// <summary>2단계 인증 필요</summary>
    TwoFactorRequired = 5,

    /// <summary>비활성 사용자</summary>
    UserNotActive = 6,

    /// <summary>기타/분류 불가 오류</summary>
    UnknownError = 99
}