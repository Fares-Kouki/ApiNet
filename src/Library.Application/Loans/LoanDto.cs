using Library.Domain.Loans;

namespace Library.Application.Loans;

public sealed record LoanDto(Guid Id, Guid BookCopyId, string MemberUserId, DateTimeOffset LoanedAt, DateTimeOffset DueAt, DateTimeOffset? ReturnedAt, LoanStatus Status);
