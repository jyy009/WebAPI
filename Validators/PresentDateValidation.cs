using System.ComponentModel.DataAnnotations;

namespace PersonApi.Validators;

public class PresentDateValidation : ValidationAttribute
{

  public PresentDateValidation()
  {

    ErrorMessage = "Start date cannot be in the past";
  }

  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    if (value is DateTime date && date >= DateTime.Now)
    {
      return ValidationResult.Success;
    }

    return new ValidationResult(ErrorMessage);
  }
}