using Library.Domain.Common;

namespace Library.Domain.Books;

public sealed class Book : AuditableEntity<BookId>
{
    private Book() : base(default) { }

    public Book(BookId id, string isbn, string title, int publicationYear, Guid authorId) : base(id)
    {
        Isbn = isbn;
        Title = title;
        PublicationYear = publicationYear;
        AuthorId = authorId;
    }

    public string Isbn { get; private set; } = default!;
    public string Title { get; private set; } = default!;
    public int PublicationYear { get; private set; }

    public Guid AuthorId { get; private set; }

    public void UpdateMetadata(string isbn, string title, int publicationYear, Guid authorId)
    {
        Isbn = isbn;
        Title = title;
        PublicationYear = publicationYear;
        AuthorId = authorId;
        Touch();
    }
}
