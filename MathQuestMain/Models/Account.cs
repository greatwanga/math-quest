using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MathQuestMain.Models
{
    public class Account : IdentityUser
    {
        public string? Name { get; set; }
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public bool IsActive { get; set; } = true;
        public DateTime? EmailConfirmedDate { get; set; }
    }
}