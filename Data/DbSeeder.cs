using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<LibraryDbContext>();
        var config = services.GetRequiredService<IConfiguration>();
        var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync();

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var account in config.GetSection("Seed:Users").GetChildren())
        {
            var email = account["Email"];
            var password = account["Password"];
            var role = account["Role"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
            {
                continue;
            }
            if (await userManager.FindByEmailAsync(email) != null) continue;

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FullName = account["FullName"] ?? email,
            };
            var result = await userManager.CreateAsync(user, password);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(user, role);
                logger.LogInformation("Seeded {Role} account {Email}", role, email);
            }
            else
            {
                logger.LogWarning("Could not seed {Email}: {Errors}", email,
                    string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        if (await db.Books.AnyAsync()) return;

        var books = new List<Book>
        {
            new() { Title = "To Kill a Mockingbird", Author = "Harper Lee", Genre = "Fiction", Year = 1960, Isbn = "9780061120084" },
            new() { Title = "1984", Author = "George Orwell", Genre = "Dystopian", Year = 1949, Isbn = "9780451524935" },
            new() { Title = "The Hobbit", Author = "J.R.R. Tolkien", Genre = "Fantasy", Year = 1937, Isbn = "9780547928227" },
            new() { Title = "Pride and Prejudice", Author = "Jane Austen", Genre = "Romance", Year = 1813, Isbn = "9780141439518" },
            new() { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Genre = "Fiction", Year = 1925, Isbn = "9780743273565" },
            new() { Title = "Clean Code", Author = "Robert C. Martin", Genre = "Programming", Year = 2008, Isbn = "9780132350884" },
            new() { Title = "The Pragmatic Programmer", Author = "Andrew Hunt", Genre = "Programming", Year = 1999, Isbn = "9780201616224" },
            new() { Title = "Dune", Author = "Frank Herbert", Genre = "Science Fiction", Year = 1965, Isbn = "9780441172719" },
            new() { Title = "Sapiens", Author = "Yuval Noah Harari", Genre = "History", Year = 2011, Isbn = "9780062316097" },
            new() { Title = "Brave New World", Author = "Aldous Huxley", Genre = "Dystopian", Year = 1932, Isbn = "9780060850524" },
        };
        var students = new List<Student>
        {
            new() { FirstName = "Ava", LastName = "Chen", Email = "ava.chen@example.com", StudentNumber = "100001" },
            new() { FirstName = "Liam", LastName = "Okafor", Email = "liam.okafor@example.com", StudentNumber = "100002" },
            new() { FirstName = "Sofia", LastName = "Martinez", Email = "sofia.martinez@example.com", StudentNumber = "100003" },
            new() { FirstName = "Noah", LastName = "Singh", Email = "noah.singh@example.com", StudentNumber = "100004" },
            new() { FirstName = "Emma", LastName = "Tremblay", Email = "emma.tremblay@example.com", StudentNumber = "100005" },
        };
        db.Books.AddRange(books);
        db.Students.AddRange(students);

        var today = DateTime.Today;
        Borrowing Loan(Book book, Student student, int daysAgo, int? returnedDaysAgo = null) => new()
        {
            Book = book,
            Student = student,
            BorrowedOn = today.AddDays(-daysAgo),
            DueDate = today.AddDays(-daysAgo + Borrowing.LoanDays),
            ReturnedOn = returnedDaysAgo.HasValue ? today.AddDays(-returnedDaysAgo.Value) : null,
        };
        db.Borrowings.AddRange(
            Loan(books[0], students[0], 40, 30),
            Loan(books[1], students[0], 5),
            Loan(books[2], students[1], 20),
            Loan(books[5], students[2], 3),
            Loan(books[5], students[3], 60, 50),
            Loan(books[1], students[4], 90, 80),
            Loan(books[7], students[3], 25),
            Loan(books[3], students[4], 10, 2));

        await db.SaveChangesAsync();
        logger.LogInformation("Seeded sample books, students and borrowings");
    }
}
