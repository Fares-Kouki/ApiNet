using FluentAssertions;
using Library.Application.Books.Commands;
using Library.Application.Exceptions;
using Library.Application.UnitTests.Helpers;
using Library.Domain.Authors;

namespace Library.Application.UnitTests.Books;

public sealed class CreateBookCommandHandlerTests
{
    [Fact]
    public async Task CreateBook_Should_Create_Book_When_Author_Exists()
    {
        var (db, connection) = SqliteInMemoryDbFactory.CreateDbContext();
        await using var _ = db;
        await using var __ = connection;

        var author = new Author(Guid.NewGuid(), "Frank Herbert");
        db.Authors.Add(author);
        await db.SaveChangesAsync();

        var handler = new CreateBookCommandHandler(db);

        var result = await handler.Handle(new CreateBookCommand("9780441172719", "Dune", 1965, author.Id), default);

        result.Title.Should().Be("Dune");
        result.AuthorId.Should().Be(author.Id);
        result.Id.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateBook_Should_Throw_Conflict_When_Isbn_Already_Exists()
    {
        var (db, connection) = SqliteInMemoryDbFactory.CreateDbContext();
        await using var _ = db;
        await using var __ = connection;

        var author = new Author(Guid.NewGuid(), "Frank Herbert");
        db.Authors.Add(author);
        await db.SaveChangesAsync();

        var handler = new CreateBookCommandHandler(db);
        await handler.Handle(new CreateBookCommand("9780441172719", "Dune", 1965, author.Id), default);

        var act = async () => await handler.Handle(new CreateBookCommand("9780441172719", "Dune (2)", 1965, author.Id), default);
        await act.Should().ThrowAsync<ConflictException>();
    }
}
