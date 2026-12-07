using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModels;

public class StudentDetailsViewModel
{
    public Student Student { get; set; } = null!;
    public List<BorrowingRow> Loans { get; set; } = new();

    public int CurrentCount => Loans.Count(l => !l.IsReturned);
    public int OverdueCount => Loans.Count(l => l.IsOverdue);
}
