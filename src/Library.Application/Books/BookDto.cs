namespace Library.Application.Books;

public sealed record BookDto(Guid Id, string Isbn, string Title, int PublicationYear, Guid AuthorId);
