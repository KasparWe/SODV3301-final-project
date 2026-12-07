using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models;

public class Borrowing : EntityBase
{
    public const int LoanDays = 14;

    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public DateTime BorrowedOn { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnedOn { get; set; }

    [NotMapped]
    public bool IsReturned => ReturnedOn.HasValue;

    [NotMapped]
    public bool IsOverdue => !IsReturned && DueDate.Date < DateTime.Today;
}
