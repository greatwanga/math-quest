namespace MathQuestTool.Models
{
    public class IdentityOptions
    {
        public const string SectionName = "Identity";
        
        public bool RequireConfirmedAccount { get; set; } = true;
        public PasswordOptions Password { get; set; } = new();
        public LockoutOptions Lockout { get; set; } = new();
    }

    public class PasswordOptions
    {
        public bool RequireDigit { get; set; } = true;
        public bool RequireLowercase { get; set; } = true;
        public bool RequireNonAlphanumeric { get; set; } = true;
        public bool RequireUppercase { get; set; } = true;
        public int RequiredLength { get; set; } = 8;
    }

    public class LockoutOptions
    {
        public int DefaultLockoutTimeSpanMinutes { get; set; } = 10;
        public int MaxFailedAccessAttempts { get; set; } = 3;
        public bool AllowedForNewUsers { get; set; } = true;
    }
}