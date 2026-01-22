using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using Library.Domain.Books;
using Library.Domain.Reservations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using AppValidationException = Library.Application.Exceptions.ValidationException;

namespace Library.Application.Reservations.Commands;

public sealed record CreateReservationCommand(Guid BookId, string? MemberUserId = null, int ExpireDays = 2) : IRequest<ReservationDto>;

public sealed class CreateReservationCommandValidator : AbstractValidator<CreateReservationCommand>
{
    public CreateReservationCommandValidator()
    {
        RuleFor(x => x.BookId).NotEmpty();
        RuleFor(x => x.ExpireDays).InclusiveBetween(1, 14);
    }
}

public sealed class CreateReservationCommandHandler(ILibraryDbContext db, IUserContext userContext, IDateTimeProvider clock)
    : IRequestHandler<CreateReservationCommand, ReservationDto>
{
    public async Task<ReservationDto> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var memberUserId = (request.MemberUserId ?? userContext.UserId)?.Trim();
        if (string.IsNullOrWhiteSpace(memberUserId))
            throw new AppValidationException([new FluentValidation.Results.ValidationFailure(nameof(request.MemberUserId), "MemberUserId is required.")]);

        if (!userContext.IsInRole("Admin") && !userContext.IsInRole("Librarian"))
        {
            if (userContext.UserId != memberUserId)
                throw new ForbiddenException("Members can only reserve for themselves.");
        }

        var bookId = new BookId(request.BookId);
        var bookExists = await db.Books.AsNoTracking().AnyAsync(b => b.Id == bookId, cancellationToken);
        if (!bookExists) throw NotFoundException.For("Book", request.BookId);

        var exists = await db.Reservations.AsNoTracking().AnyAsync(r => r.BookId == bookId && r.MemberUserId == memberUserId && r.Status == ReservationStatus.Active, cancellationToken);
        if (exists) throw new ConflictException("Active reservation already exists for this user and book.");

        var now = clock.UtcNow;
        var reservation = new Reservation(Guid.NewGuid(), bookId, memberUserId, now, now.AddDays(request.ExpireDays));
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync(cancellationToken);

        return new ReservationDto(reservation.Id, reservation.BookId.Value, reservation.MemberUserId, reservation.CreatedAt, reservation.ExpiresAt, reservation.Status);
    }
}
