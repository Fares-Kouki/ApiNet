using Library.Domain.Common;

namespace Library.Domain.Authors;

public sealed class Author : AuditableEntity<Guid>
{
    private Author() : base(Guid.Empty) { }

    public Author(Guid id, string fullName) : base(id)
    {
        FullName = fullName;
    }

    public string FullName { get; private set; } = default!;

    public void Rename(string fullName)
    {
        FullName = fullName;
        Touch();
    }
}
