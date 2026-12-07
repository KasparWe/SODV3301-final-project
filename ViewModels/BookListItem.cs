namespace LibraryManagementSystem.ViewModels;

public class BookListItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Author { get; set; } = "";
    public string Genre { get; set; } = "";
    public int Year { get; set; }
    public bool IsAvailable { get; set; }
}
