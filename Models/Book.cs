using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Validation;

namespace LibraryManagementSystem.Models;

public class Book : EntityBase
{
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(200, ErrorMessage = "Title cannot be longer than 200 characters.")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Author is required.")]
    [StringLength(100, ErrorMessage = "Author cannot be longer than 100 characters.")]
    public string Author { get; set; } = "";

    [Required(ErrorMessage = "Genre is required.")]
    [StringLength(50, ErrorMessage = "Genre cannot be longer than 50 characters.")]
    public string Genre { get; set; } = "";

    [Range(1000, 2100, ErrorMessage = "Year must be between 1000 and 2100.")]
    [NotInFuture]
    public int Year { get; set; }

    [Display(Name = "ISBN")]
    [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "ISBN must be 10 or 13 digits.")]
    public string? Isbn { get; set; }

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
