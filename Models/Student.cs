using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models;

public class Student : EntityBase
{
    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50, ErrorMessage = "First name cannot be longer than 50 characters.")]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50, ErrorMessage = "Last name cannot be longer than 50 characters.")]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(256)]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Student number is required.")]
    [RegularExpression(@"^\d{6}$", ErrorMessage = "Student number must be exactly 6 digits.")]
    [Display(Name = "Student number")]
    public string StudentNumber { get; set; } = "";

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}";

    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
