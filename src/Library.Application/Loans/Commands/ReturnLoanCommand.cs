using FluentValidation;
using Library.Application.Common.Abstractions;
using Library.Application.Exceptions;
using Library.Domain.Loans;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Loans.Commands;

public sealed record ReturnLoanCommand(Guid LoanId) : IRequest;

public sealed class ReturnLoanCommandValidator : AbstractValidator<ReturnLoanCommand>
{
    public ReturnLoanCommandValidator()
    {
        RuleFor(x => x.LoanId).NotEmpty();
    }
}

public sealed class ReturnLoanCommandHandler(ILibraryDbContext db, IUserContext userContext, IDateTimeProvider clock)
    : IRequestHandler<ReturnLoanCommand>
{
    public async Task Handle(ReturnLoanCommand request, CancellationToken cancellationToken)
    {
        if (!userContext.IsInRole("Admin") && !userContext.IsInRole("Librarian"))
            throw new ForbiddenException("Only Admin/Librarian can return a loan.");

        var loan = await db.Loans.FirstOrDefaultAsync(l => l.Id == request.LoanId, cancellationToken);
        if (loan is null) throw NotFoundException.For("Loan", request.LoanId);

        if (loan.Status == LoanStatus.Returned)
            return;

        loan.MarkReturned(clock.UtcNow);

        var copy = await db.BookCopies.FirstOrDefaultAsync(c => c.Id == loan.BookCopyId, cancellationToken);
        if (copy is null) throw new NotFoundException("BookCopy for this loan not found.");

        copy.MarkReturned();

        await db.SaveChangesAsync(cancellationToken);
    }
}
