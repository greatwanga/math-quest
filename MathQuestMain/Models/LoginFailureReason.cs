namespace MathQuestMain.Models
{
    public enum LoginFailureReason
    {
        Success = 0,
        InvalidPassword = 1,
        UserNotFound = 2,
        EmailNotConfirmed = 3,
        UserLockedOut = 4,
        TwoFactorRequired = 5,
        UserNotActive = 6,
        UnknownError = 99
    }
}