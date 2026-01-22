using Library.Application.Common.Abstractions;
using Library.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Books.Queries;

public sealed record SearchBooksQuery(string? Q, Guid? AuthorId, int Page = 1, int PageSize = 20) : IRequest<PagedResult<BookDto>>;

public sealed class SearchBooksQueryHandler(ILibraryDbContext db) : IRequestHandler<SearchBooksQuery, PagedResult<BookDto>>
{
    public async Task<PagedResult<BookDto>> Handle(SearchBooksQuery request, CancellationToken cancellationToken)
    {
        var query = db.Books.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var q = request.Q.Trim();
            query = query.Where(b => EF.Functions.Like(b.Title, $"%{q}%") || EF.Functions.Like(b.Isbn, $"%{q}%"));
        }

        if (request.AuthorId.HasValue)
            query = query.Where(b => b.AuthorId == request.AuthorId.Value);

        var total = await query.CountAsync(cancellationToken);

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(b => b.Title)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookDto(b.Id.Value, b.Isbn, b.Title, b.PublicationYear, b.AuthorId))
            .ToListAsync(cancellationToken);

        return new PagedResult<BookDto>(items, total, page, pageSize);
    }
}
