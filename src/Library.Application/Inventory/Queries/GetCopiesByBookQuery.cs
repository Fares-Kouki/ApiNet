using Library.Application.Common.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Inventory.Queries;

public sealed record GetCopiesByBookQuery(Guid BookId) : IRequest<IReadOnlyList<BookCopyDto>>;

public sealed class GetCopiesByBookQueryHandler(ILibraryDbContext db) : IRequestHandler<GetCopiesByBookQuery, IReadOnlyList<BookCopyDto>>
{
    public async Task<IReadOnlyList<BookCopyDto>> Handle(GetCopiesByBookQuery request, CancellationToken cancellationToken)
    {
        var bookId = new Library.Domain.Books.BookId(request.BookId);
        var copies = await db.BookCopies.AsNoTracking()
            .Where(c => c.BookId == bookId)
            .OrderBy(c => c.InventoryCode)
            .Select(c => new BookCopyDto(c.Id, c.BookId.Value, c.InventoryCode, c.Status))
            .ToListAsync(cancellationToken);

        return copies;
    }
}
