namespace MathQuestMain.Models
{
    public class RegistrationInfo
    {
        public string IpAddress { get; set; } = string.Empty;
        public string? UserAgent { get; set; }
        public string? ReferrerUrl { get; set; }
        public string? Source { get; set; }
        public DateTime AttemptTime { get; set; }
    }
}