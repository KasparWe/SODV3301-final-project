namespace LibraryManagementSystem.ViewModels;

public class DashboardViewModel
{
    public int TotalBooks { get; set; }
    public int AvailableBooks { get; set; }
    public int TotalStudents { get; set; }
    public int ActiveLoans { get; set; }
    public int OverdueLoans { get; set; }
    public List<BorrowingRow> Overdue { get; set; } = new();
    public List<BorrowingRow> RecentLoans { get; set; } = new();
}
