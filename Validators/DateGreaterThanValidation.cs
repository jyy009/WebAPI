using System.ComponentModel.DataAnnotations;

public class DateGreaterThanValidation : ValidationAttribute
{

  private readonly string _otherProperty;
  public DateGreaterThanValidation(string otherProperty) {
    _otherProperty = otherProperty;
    ErrorMessage = "Start date can't be greater than end date";
  }

  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    var otherProp = validationContext.ObjectType.GetProperty(_otherProperty);
    if (otherProp == null) return new ValidationResult("Unknown property");

    var otherValue = otherProp.GetValue(validationContext.ObjectInstance);


    if (value is not DateTime thisDate || otherValue is not DateTime otherDate)
      return new ValidationResult("Invalid date values");

    return thisDate > otherDate
        ? ValidationResult.Success
        : new ValidationResult(ErrorMessage ?? $"Date must be later than {_otherProperty}");
  }
}