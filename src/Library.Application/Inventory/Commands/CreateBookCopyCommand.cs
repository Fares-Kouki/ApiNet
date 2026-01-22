using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using Library.Domain.Books;
using Library.Domain.Inventory;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Inventory.Commands;

public sealed record CreateBookCopyCommand(Guid BookId, string InventoryCode) : IRequest<BookCopyDto>;

public sealed class CreateBookCopyCommandValidator : AbstractValidator<CreateBookCopyCommand>
{
    public CreateBookCopyCommandValidator()
    {
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.InventoryCode).NotEmpty().MaximumLength(64);
    }
}

public sealed class CreateBookCopyCommandHandler(ILibraryDbContext db, IUserContext userContext) : IRequestHandler<CreateBookCopyCommand, BookCopyDto>
{
    public async Task<BookCopyDto> Handle(CreateBookCopyCommand request, CancellationToken cancellationToken)
    {
        if (!userContext.IsInRole("Admin") && !userContext.IsInRole("Librarian"))
            throw new ForbiddenException("Only Admin/Librarian can create book copies.");

        var bookId = new BookId(request.BookId);
        var bookExists = await db.Books.AsNoTracking().AnyAsync(b => b.Id == bookId, cancellationToken);
        if (!bookExists) throw NotFoundException.For("Book", request.BookId);

        var code = request.InventoryCode.Trim();
        var exists = await db.BookCopies.AsNoTracking().AnyAsync(c => c.InventoryCode == code, cancellationToken);
        if (exists) throw new ConflictException($"InventoryCode '{code}' already exists.");

        var copy = new BookCopy(Guid.NewGuid(), bookId, code);
        db.BookCopies.Add(copy);
        await db.SaveChangesAsync(cancellationToken);

        return new BookCopyDto(copy.Id, copy.BookId.Value, copy.InventoryCode, copy.Status);
    }
}
