namespace Library.Domain.Common;

public abstract class AuditableEntity<TId> : Entity<TId>
{
    protected AuditableEntity(TId id) : base(id) { }

    public DateTimeOffset CreatedAt { get; protected set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? UpdatedAt { get; private set; }

    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}
