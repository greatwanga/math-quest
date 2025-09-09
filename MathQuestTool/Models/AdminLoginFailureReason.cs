namespace MathQuestTool.Models
{
    public enum AdminLoginFailureReason
    {
        Success = 0,
        InvalidPassword = 1,
        AdminNotFound = 2,
        EmailNotConfirmed = 3,
        AdminLockedOut = 4,
        TwoFactorRequired = 5,
        AdminNotActive = 6,
        InsufficientAdminLevel = 7,
        UnknownError = 99
    }
}