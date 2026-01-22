using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using Library.Domain.Books;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Books.Commands;

public sealed record CreateBookCommand(string Isbn, string Title, int PublicationYear, Guid AuthorId) : IRequest<BookDto>;

public sealed class CreateBookCommandValidator : AbstractValidator<CreateBookCommand>
{
    public CreateBookCommandValidator()
    {
        RuleFor(x => x.Isbn).NotEmpty().MaximumLength(32);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(256);
        RuleFor(x => x.PublicationYear).InclusiveBetween(1400, DateTime.UtcNow.Year + 1);
        RuleFor(x => x.AuthorId).NotEmpty();
    }
}

public sealed class CreateBookCommandHandler(ILibraryDbContext db) : IRequestHandler<CreateBookCommand, BookDto>
{
    public async Task<BookDto> Handle(CreateBookCommand request, CancellationToken cancellationToken)
    {
        var authorExists = await db.Authors.AsNoTracking().AnyAsync(a => a.Id == request.AuthorId, cancellationToken);
        if (!authorExists) throw NotFoundException.For("Author", request.AuthorId);

        var isbn = request.Isbn.Trim();
        var exists = await db.Books.AsNoTracking().AnyAsync(b => b.Isbn == isbn, cancellationToken);
        if (exists) throw new ConflictException($"Book with ISBN '{isbn}' already exists.");

        var book = new Book(BookId.New(), isbn, request.Title.Trim(), request.PublicationYear, request.AuthorId);
        db.Books.Add(book);
        await db.SaveChangesAsync(cancellationToken);

        return new BookDto(book.Id.Value, book.Isbn, book.Title, book.PublicationYear, book.AuthorId);
    }
}
