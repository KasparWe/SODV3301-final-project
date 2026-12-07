using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LibraryManagementSystem.ViewModels;

public class BorrowViewModel
{
    [Required(ErrorMessage = "Choose a book.")]
    [Display(Name = "Book")]
    public int? BookId { get; set; }

    [Required(ErrorMessage = "Choose a student.")]
    [Display(Name = "Student")]
    public int? StudentId { get; set; }

    [Range(1, 60, ErrorMessage = "Loan length must be between 1 and 60 days.")]
    [Display(Name = "Loan length (days)")]
    public int LoanDays { get; set; } = Models.Borrowing.LoanDays;

    public IEnumerable<SelectListItem> Books { get; set; } = new List<SelectListItem>();

    public IEnumerable<SelectListItem> Students { get; set; } = new List<SelectListItem>();
}
