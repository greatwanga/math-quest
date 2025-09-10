namespace MathQuest.Domain.Enums;

/// <summary>
/// 관리자 등급. 정책/Role 이름과 1:1 매핑됩니다.
/// 숫자가 작을수록 상위 권한입니다.
/// </summary>
public enum AdminLevel
{
    /// <summary>최고 관리자</summary>
    SuperAdmin = 0,

    /// <summary>일반 관리자</summary>
    Admin = 1,

    /// <summary>운영자</summary>
    Operator = 2,

    /// <summary>조회 전용</summary>
    Viewer = 3
}