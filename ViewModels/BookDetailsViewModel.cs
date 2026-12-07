using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.ViewModels;

public class BookDetailsViewModel
{
    public Book Book { get; set; } = null!;
    public BorrowingRow? CurrentLoan { get; set; }
    public List<BorrowingRow> History { get; set; } = new();

    public bool IsAvailable => CurrentLoan == null;
}
