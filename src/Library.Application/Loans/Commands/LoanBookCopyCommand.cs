using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using Library.Domain.Inventory;
using Library.Domain.Loans;
using MediatR;
using Microsoft.EntityFrameworkCore;
using AppValidationException = Library.Application.Exceptions.ValidationException;

namespace Library.Application.Loans.Commands;

public sealed record LoanBookCopyCommand(Guid BookCopyId, string? MemberUserId = null, int LoanDays = 14) : IRequest<LoanDto>;

public sealed class LoanBookCopyCommandValidator : AbstractValidator<LoanBookCopyCommand>
{
    public LoanBookCopyCommandValidator()
    {
        RuleFor(x => x.BookCopyId).NotEmpty();
        RuleFor(x => x.LoanDays).InclusiveBetween(1, 60);
    }
}

public sealed class LoanBookCopyCommandHandler(ILibraryDbContext db, IUserContext userContext, IDateTimeProvider clock)
    : IRequestHandler<LoanBookCopyCommand, LoanDto>
{
    public async Task<LoanDto> Handle(LoanBookCopyCommand request, CancellationToken cancellationToken)
    {
        if (!userContext.IsInRole("Admin") && !userContext.IsInRole("Librarian"))
            throw new ForbiddenException("Only Admin/Librarian can loan a copy.");

        var memberUserId = (request.MemberUserId ?? userContext.UserId)?.Trim();
        if (string.IsNullOrWhiteSpace(memberUserId))
            throw new AppValidationException([new FluentValidation.Results.ValidationFailure(nameof(request.MemberUserId), "MemberUserId is required.")]);

        var copy = await db.BookCopies.FirstOrDefaultAsync(c => c.Id == request.BookCopyId, cancellationToken);
        if (copy is null) throw NotFoundException.For("BookCopy", request.BookCopyId);

        if (copy.Status != BookCopyStatus.Available)
            throw new ConflictException($"Copy is not available (status={copy.Status}).");

        var hasActiveLoan = await db.Loans.AsNoTracking().AnyAsync(l => l.BookCopyId == copy.Id && l.Status != LoanStatus.Returned, cancellationToken);
        if (hasActiveLoan)
            throw new ConflictException("Copy already has an active loan.");

        var activeReservations = await db.Reservations.AsNoTracking()
            .Where(r => r.BookId == copy.BookId && r.Status == Domain.Reservations.ReservationStatus.Active)
            .ToListAsync(cancellationToken);

        var activeReservation = activeReservations
            .OrderBy(r => r.CreatedAt)
            .FirstOrDefault();

        if (activeReservation is not null && activeReservation.MemberUserId != memberUserId)
            throw new ConflictException("This book is reserved by another member.");

        copy.MarkOnLoan();

        var now = clock.UtcNow;
        var loan = new Loan(Guid.NewGuid(), copy.Id, memberUserId, now, now.AddDays(request.LoanDays));
        db.Loans.Add(loan);

        if (activeReservation is not null && activeReservation.MemberUserId == memberUserId)
        {
            var tracked = await db.Reservations.FirstAsync(r => r.Id == activeReservation.Id, cancellationToken);
            tracked.Fulfill();
        }

        await db.SaveChangesAsync(cancellationToken);

        return new LoanDto(loan.Id, loan.BookCopyId, loan.MemberUserId, loan.LoanedAt, loan.DueAt, loan.ReturnedAt, loan.Status);
    }
}
