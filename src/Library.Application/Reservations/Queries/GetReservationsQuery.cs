using Library.Application.Common.Abstractions;
using Library.Application.Common.Models;
using Library.Domain.Reservations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Reservations.Queries;

public sealed record GetReservationsQuery(string? MemberUserId, Guid? BookId, ReservationStatus? Status, int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<ReservationDto>>;

public sealed class GetReservationsQueryHandler(ILibraryDbContext db) : IRequestHandler<GetReservationsQuery, PagedResult<ReservationDto>>
{
    public async Task<PagedResult<ReservationDto>> Handle(GetReservationsQuery request, CancellationToken cancellationToken)
    {
        var query = db.Reservations.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.MemberUserId))
        {
            var member = request.MemberUserId.Trim();
            query = query.Where(r => r.MemberUserId == member);
        }

        if (request.BookId.HasValue)
        {
            var bookId = new Library.Domain.Books.BookId(request.BookId.Value);
            query = query.Where(r => r.BookId == bookId);
        }

        if (request.Status.HasValue)
            query = query.Where(r => r.Status == request.Status.Value);

        var total = await query.CountAsync(cancellationToken);
        var page = Math.Max(1, request.Page);
        var pageSize = Math.Clamp(request.PageSize, 1, 100);

        var items = await query
            .OrderByDescending(r => r.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReservationDto(r.Id, r.BookId.Value, r.MemberUserId, r.CreatedAt, r.ExpiresAt, r.Status))
            .ToListAsync(cancellationToken);

        return new PagedResult<ReservationDto>(items, total, page, pageSize);
    }
}
