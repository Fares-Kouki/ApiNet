using Library.Domain.Common;

namespace Library.Domain.Loans;

public sealed class Loan : AuditableEntity<Guid>
{
    private Loan() : base(Guid.Empty) { }

    public Loan(Guid id, Guid bookCopyId, string memberUserId, DateTimeOffset loanedAt, DateTimeOffset dueAt) : base(id)
    {
        BookCopyId = bookCopyId;
        MemberUserId = memberUserId;
        LoanedAt = loanedAt;
        DueAt = dueAt;
        Status = LoanStatus.Active;
    }

    public Guid BookCopyId { get; private set; }
    public string MemberUserId { get; private set; } = default!;

    public DateTimeOffset LoanedAt { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public DateTimeOffset? ReturnedAt { get; private set; }

    public LoanStatus Status { get; private set; }

    public void MarkReturned(DateTimeOffset returnedAt)
    {
        if (Status == LoanStatus.Returned)
            return;

        ReturnedAt = returnedAt;
        Status = LoanStatus.Returned;
        Touch();
    }

    public void RecomputeOverdue(DateTimeOffset now)
    {
        if (Status == LoanStatus.Returned)
            return;

        Status = now > DueAt ? LoanStatus.Overdue : LoanStatus.Active;
    }
}
