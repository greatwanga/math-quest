namespace MathQuest.Domain.Entities.Base;

public abstract class AuditableEntity<TId> : Entity<TId>
{
    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; protected set; }

    protected void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}