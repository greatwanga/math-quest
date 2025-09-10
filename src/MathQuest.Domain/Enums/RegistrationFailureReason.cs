namespace MathQuest.Domain.Enums;

/// <summary>
/// 회원가입 실패 사유. 성공은 로그의 IsSuccess로 구분.
/// </summary>
public enum RegistrationFailureReason
{
    /// <summary>이미 사용 중인 이메일</summary>
    EmailAlreadyExists = 1,

    /// <summary>약한 비밀번호 정책 미준수</summary>
    WeakPassword = 2,

    /// <summary>유효하지 않은 이메일 형식/도메인</summary>
    InvalidEmail = 3,

    /// <summary>기타/분류 불가 오류</summary>
    Unknown = 99
}