using MathQuest.Domain.Entities;

namespace MathQuest.Infrastructure.Identity.Mapping;

public static class UserMappingExtensions
{
    public static AppUser ToPersistence(this User u) =>
        new()
        {
            Id = u.Id,
            Email = u.Email,
            UserName = u.Email,
            Name = u.Name,
            IsActive = u.IsActive,
            EmailConfirmed = u.EmailConfirmedAt != null,
            EmailConfirmedAt = u.EmailConfirmedAt,
            CreatedAt = u.CreatedAt
        };

    public static User ToDomain(this AppUser a)
    {
        if (string.IsNullOrWhiteSpace(a.Email))
            throw new InvalidOperationException("Persisted user has no email.");
        var user = User.Create(a.Id, a.Email, a.Name);
        if (!a.IsActive) user.Deactivate();
        if (a.EmailConfirmedAt.HasValue) user.ConfirmEmail();
        return user;
    }

    public static void ApplyDomain(this AppUser target, User source)
    {
        target.Name = source.Name;
        target.IsActive = source.IsActive;
        if (source.EmailConfirmedAt.HasValue)
        {
            target.EmailConfirmed = true;
            target.EmailConfirmedAt = source.EmailConfirmedAt;
        }
    }
}