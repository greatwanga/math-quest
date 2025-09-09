using System.ComponentModel.DataAnnotations;

namespace MathQuestMain.Models
{
    public class RegistrationLog
    {
        public int Id { get; set; }
        
        public string? UserId { get; set; } // 성공 시에만 값 존재
        
        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = string.Empty;
        
        [MaxLength(100)]
        public string? Name { get; set; }
        
        public bool IsSuccess { get; set; }
        
        [MaxLength(100)]
        public string? FailureReason { get; set; }
        
        [Required]
        [MaxLength(45)]
        public string IpAddress { get; set; } = string.Empty;
        
        [MaxLength(500)]
        public string? UserAgent { get; set; }
        
        [MaxLength(100)]
        public string? ReferrerUrl { get; set; }
        
        [MaxLength(50)]
        public string? RegistrationSource { get; set; } // "web", "mobile", "api" 등
        
        public DateTime AttemptTime { get; set; } = DateTime.Now;
        
        // Navigation Property (성공한 경우에만)
        public virtual Account? Account { get; set; }
    }
}