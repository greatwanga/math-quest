using Microsoft.AspNetCore.Identity;

namespace MathQuestTool.Models
{
    public class Admin : IdentityUser
    {
        public string? Name { get; set; }
        public string? Department { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public DateTime? LastLoginDate { get; set; }
        public bool IsActive { get; set; } = true;
        public string AdminLevel { get; set; } = "Standard"; // Standard, Super, Master
    }
}