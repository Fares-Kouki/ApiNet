using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Reservations.Commands;

public sealed record CancelReservationCommand(Guid ReservationId) : IRequest;

public sealed class CancelReservationCommandValidator : AbstractValidator<CancelReservationCommand>
{
    public CancelReservationCommandValidator()
    {
        RuleFor(x => x.ReservationId).NotEmpty();
    }
}

public sealed class CancelReservationCommandHandler(ILibraryDbContext db, IUserContext userContext) : IRequestHandler<CancelReservationCommand>
{
    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await db.Reservations.FirstOrDefaultAsync(r => r.Id == request.ReservationId, cancellationToken);
        if (reservation is null) throw NotFoundException.For("Reservation", request.ReservationId);

        if (!userContext.IsInRole("Admin") && !userContext.IsInRole("Librarian"))
        {
            if (reservation.MemberUserId != userContext.UserId)
                throw new ForbiddenException("Members can only cancel their own reservation.");
        }

        reservation.Cancel();
        await db.SaveChangesAsync(cancellationToken);
    }
}
