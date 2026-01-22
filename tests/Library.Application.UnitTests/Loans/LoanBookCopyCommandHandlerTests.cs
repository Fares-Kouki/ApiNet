using FluentAssertions;
using Library.Application.Exceptions;
using Library.Application.Loans.Commands;
using Library.Application.UnitTests.Helpers;
using Library.Domain.Authors;
using Library.Domain.Books;
using Library.Domain.Inventory;

namespace Library.Application.UnitTests.Loans;

public sealed class LoanBookCopyCommandHandlerTests
{
    [Fact]
    public async Task LoanBookCopy_Should_Create_Loan_And_Mark_Copy_OnLoan()
    {
        var (db, connection) = SqliteInMemoryDbFactory.CreateDbContext();
        await using var _ = db;
        await using var __ = connection;

        var author = new Author(Guid.NewGuid(), "Test Author");
        var book = new Book(BookId.New(), "123", "Test", 2020, author.Id);
        var copy = new BookCopy(Guid.NewGuid(), book.Id, "INV-1");

        db.Authors.Add(author);
        db.Books.Add(book);
        db.BookCopies.Add(copy);
        await db.SaveChangesAsync();

        var userContext = new FakeUserContext(userId: "librarian", roles: ["Librarian"]);
        var clock = new FixedDateTimeProvider(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));

        var handler = new LoanBookCopyCommandHandler(db, userContext, clock);

        var result = await handler.Handle(new LoanBookCopyCommand(copy.Id, MemberUserId: "member-1", LoanDays: 7), default);

        result.BookCopyId.Should().Be(copy.Id);
        result.MemberUserId.Should().Be("member-1");

        var trackedCopy = db.BookCopies.Single(c => c.Id == copy.Id);
        trackedCopy.Status.Should().Be(BookCopyStatus.OnLoan);
    }

    [Fact]
    public async Task LoanBookCopy_Should_Throw_Forbidden_For_Member()
    {
        var (db, connection) = SqliteInMemoryDbFactory.CreateDbContext();
        await using var _ = db;
        await using var __ = connection;

        var userContext = new FakeUserContext(userId: "member-1", roles: ["Member"]);
        var clock = new FixedDateTimeProvider(DateTimeOffset.UtcNow);

        var handler = new LoanBookCopyCommandHandler(db, userContext, clock);

        var act = async () => await handler.Handle(new LoanBookCopyCommand(Guid.NewGuid(), MemberUserId: "member-1"), default);
        await act.Should().ThrowAsync<ForbiddenException>();
    }
}
