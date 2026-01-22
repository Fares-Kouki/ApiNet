using Library.Application.Common.Abstractions;
using Library.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Authors.Queries;

public sealed record SearchAuthorsQuery(string? Q, int Page = 1, int PageSize = 20) : IRequest<PagedResult<AuthorDto>>;

public sealed class SearchAuthorsQueryHandler(ILibraryDbContext db) : IRequestHandler<SearchAuthorsQuery, PagedResult<AuthorDto>>
{
    public async Task<PagedResult<AuthorDto>> Handle(SearchAuthorsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Authors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Q))
        {
            var q = request.Q.Trim();
            query = query.Where(a => EF.Functions.Like(a.FullName, $"%{q}%"));
        }

        var total = await query.CountAsync(cancellationToken);

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderBy(a => a.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuthorDto(a.Id, a.FullName))
            .ToListAsync(cancellationToken);

        return new PagedResult<AuthorDto>(items, total, page, pageSize);
    }
}
