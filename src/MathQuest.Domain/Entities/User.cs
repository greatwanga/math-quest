using MathQuest.Domain.Entities.Base;

namespace MathQuest.Domain.Entities;

public class User : AuditableEntity<string>
{
    private User() { } // for serializer / ORM

    public string Email { get; private set; } = string.Empty;
    public string? Name { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTimeOffset? EmailConfirmedAt { get; private set; }

    public static User Create(string id, string email, string? name = null)
    {
        return new User
        {
            Id = id,
            Email = email,
            Name = name,
            CreatedAt = DateTimeOffset.UtcNow,
            IsActive = true
        };
    }

    public void ConfirmEmail()
    {
        if (EmailConfirmedAt is null)
        {
            EmailConfirmedAt = DateTimeOffset.UtcNow;
            Touch();
        }
    }

    public void Deactivate()
    {
        if (IsActive)
        {
            IsActive = false;
            Touch();
        }
    }

    public void Activate()
    {
        if (!IsActive)
        {
            IsActive = true;
            Touch();
        }
    }

    public void ChangeName(string? name)
    {
        if (Name != name)
        {
            Name = name;
            Touch();
        }
    }

    public bool CanLogin() => IsActive && (EmailConfirmedAt != null);
}