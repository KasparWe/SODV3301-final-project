using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModels;

public class BorrowingRow
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = "";
    public int StudentId { get; set; }
    public string StudentName { get; set; } = "";
    public DateTime BorrowedOn { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedOn { get; set; }

    public bool IsReturned => ReturnedOn.HasValue;
    public bool IsOverdue => !IsReturned && DueDate.Date < DateTime.Today;
}

public static class BorrowingQueries
{
    public static IQueryable<BorrowingRow> ToRows(this IQueryable<Borrowing> query) =>
        query.Select(b => new BorrowingRow
        {
            Id = b.Id,
            BookId = b.BookId,
            BookTitle = b.Book.Title,
            StudentId = b.StudentId,
            StudentName = b.Student.FirstName + " " + b.Student.LastName,
            BorrowedOn = b.BorrowedOn,
            DueDate = b.DueDate,
            ReturnedOn = b.ReturnedOn,
        });
}
