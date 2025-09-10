using Microsoft.AspNetCore.Identity;

namespace MathQuest.Infrastructure.Identity;

public class AppUser : IdentityUser
{
    public string? Name { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTimeOffset? EmailConfirmedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastLoginAt { get; set; }
}