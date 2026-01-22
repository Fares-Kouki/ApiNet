using Library.Domain.Authors;
using Library.Domain.Books;
using Library.Domain.Inventory;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Library.Infrastructure.Persistence;

public static class DbInitializer
{
    public static readonly string[] Roles = ["Admin", "Librarian", "Member"]; 

    public static async Task InitializeAsync(LibraryDbContext db, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, CancellationToken ct = default)
    {
        var pending = await db.Database.GetPendingMigrationsAsync(ct);
        if (pending.Any())
            await db.Database.MigrateAsync(ct);
        else
            await db.Database.EnsureCreatedAsync(ct);

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        await EnsureUserAsync(userManager, roleManager, email: "admin@local", password: "Password1!", role: "Admin");
        await EnsureUserAsync(userManager, roleManager, email: "librarian@local", password: "Password1!", role: "Librarian");
        await EnsureUserAsync(userManager, roleManager, email: "member@local", password: "Password1!", role: "Member");

        if (!await db.Authors.AnyAsync(ct))
        {
            var a1 = new Author(Guid.NewGuid(), "Isaac Asimov");
            var a2 = new Author(Guid.NewGuid(), "Ursula K. Le Guin");

            var b1 = new Book(BookId.New(), "9780553293357", "Foundation", 1951, a1.Id);
            var b2 = new Book(BookId.New(), "9780441478125", "The Left Hand of Darkness", 1969, a2.Id);

            var c11 = new BookCopy(Guid.NewGuid(), b1.Id, "FOUND-0001");
            var c12 = new BookCopy(Guid.NewGuid(), b1.Id, "FOUND-0002");
            var c21 = new BookCopy(Guid.NewGuid(), b2.Id, "LHD-0001");

            db.Authors.AddRange(a1, a2);
            db.Books.AddRange(b1, b2);
            db.BookCopies.AddRange(c11, c12, c21);

            await db.SaveChangesAsync(ct);
        }
    }

    private static async Task EnsureUserAsync(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var created = await userManager.CreateAsync(user, password);
            if (!created.Succeeded)
                throw new InvalidOperationException($"Cannot seed user {email}: {string.Join(", ", created.Errors.Select(e => e.Description))}");
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
            await userManager.AddToRoleAsync(user, role);
        }
    }
}
