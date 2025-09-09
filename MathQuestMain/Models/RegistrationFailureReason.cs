namespace MathQuestMain.Models
{
    public enum RegistrationFailureReason
    {
        Success = 0,
        EmailAlreadyExists = 1,
        WeakPassword = 2,
        InvalidEmail = 3,
        InvalidName = 4,
        ValidationError = 5,
        ServerError = 6,
        SpamDetected = 7,
        UnknownError = 99
    }
}