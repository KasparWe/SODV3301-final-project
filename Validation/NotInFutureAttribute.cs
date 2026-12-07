using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Validation;

public class NotInFutureAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is int year && year > DateTime.Today.Year)
        {
            return new ValidationResult("Year cannot be in the future.");
        }
        return ValidationResult.Success;
    }
}
