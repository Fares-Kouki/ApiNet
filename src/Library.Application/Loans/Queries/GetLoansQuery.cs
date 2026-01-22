using Library.Application.Common.Abstractions;
using Library.Application.Common.Models;
using Library.Domain.Loans;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Loans.Queries;

public sealed record GetLoansQuery(string? MemberUserId, LoanStatus? Status, int Page = 1, int PageSize = 20) : IRequest<PagedResult<LoanDto>>;

public sealed class GetLoansQueryHandler(ILibraryDbContext db) : IRequestHandler<GetLoansQuery, PagedResult<LoanDto>>
{
    public async Task<PagedResult<LoanDto>> Handle(GetLoansQuery request, CancellationToken cancellationToken)
    {
        var query = db.Loans.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.MemberUserId))
        {
            var member = request.MemberUserId.Trim();
            query = query.Where(l => l.MemberUserId == member);
        }

        if (request.Status.HasValue)
            query = query.Where(l => l.Status == request.Status.Value);

        var total = await query.CountAsync(cancellationToken);

        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(l => l.LoanedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(l => new LoanDto(l.Id, l.BookCopyId, l.MemberUserId, l.LoanedAt, l.DueAt, l.ReturnedAt, l.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<LoanDto>(items, total, page, pageSize);
    }
}
