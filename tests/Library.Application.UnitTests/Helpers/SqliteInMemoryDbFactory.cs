using Library.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.UnitTests.Helpers;

public static class SqliteInMemoryDbFactory
{
    public static (LibraryDbContext Db, SqliteConnection Connection) CreateDbContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlite(connection)
            .Options;

        var db = new LibraryDbContext(options);
        db.Database.EnsureCreated();

        return (db, connection);
    }
}
