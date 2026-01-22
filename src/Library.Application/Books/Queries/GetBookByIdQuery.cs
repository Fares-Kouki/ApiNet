using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Books.Queries;

public sealed record GetBookByIdQuery(Guid Id) : IRequest<BookDto>;

public sealed class GetBookByIdQueryHandler(ILibraryDbContext db) : IRequestHandler<GetBookByIdQuery, BookDto>
{
    public async Task<BookDto> Handle(GetBookByIdQuery request, CancellationToken cancellationToken)
    {
        var bookId = new Library.Domain.Books.BookId(request.Id);
        var book = await db.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == bookId, cancellationToken);
        if (book is null) throw NotFoundException.For("Book", request.Id);
        return new BookDto(book.Id.Value, book.Isbn, book.Title, book.PublicationYear, book.AuthorId);
    }
}
