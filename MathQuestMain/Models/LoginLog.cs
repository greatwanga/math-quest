using System.ComponentModel.DataAnnotations;

namespace MathQuestMain.Models
{
    public class LoginLog
    {
        public int Id { get; set; }
        
        [Required]
        public string UserId { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
        
        public bool IsSuccess { get; set; }
        
        [MaxLength(100)]
        public string? FailureReason { get; set; }
        
        [Required]
        [MaxLength(45)]
        public string IpAddress { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? UserAgent { get; set; }
        
        public DateTime LoginAttemptTime { get; set; } = DateTime.Now;
        
        // Navigation Property
        public virtual Account Account { get; set; } = null!;
    }
}