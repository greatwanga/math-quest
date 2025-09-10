namespace MathQuest.Domain.Enums;

public static class AdminLevelExtensions
{
    /// <summary>
    /// 등급에 대응하는 Role 이름을 반환합니다.
    /// </summary>
    public static string ToRoleName(this AdminLevel level) => level switch
    {
        AdminLevel.SuperAdmin => "SuperAdmin",
        AdminLevel.Admin      => "Admin",
        AdminLevel.Operator   => "Operator",
        AdminLevel.Viewer     => "Viewer",
        _ => "User"
    };

    /// <summary>
    /// 상위 등급 포함 접근 판단(예: AdminOrAbove).
    /// SuperAdmin=0 이 최상위(작을수록 상위)입니다.
    /// </summary>
    public static bool IsAtLeast(this AdminLevel level, AdminLevel threshold)
        => level <= threshold;
}