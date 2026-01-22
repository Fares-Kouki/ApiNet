using Library.Domain.Authors;
using Library.Domain.Books;
using Library.Domain.Inventory;
using Library.Domain.Loans;
using Library.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace Library.Application.Common.Abstractions;

public interface ILibraryDbContext
{
    DbSet<Author> Authors { get; }
    DbSet<Book> Books { get; }
    DbSet<BookCopy> BookCopies { get; }
    DbSet<Loan> Loans { get; }
    DbSet<Reservation> Reservations { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
