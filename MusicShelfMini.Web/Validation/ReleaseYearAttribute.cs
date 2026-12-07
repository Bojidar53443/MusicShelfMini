using System.ComponentModel.DataAnnotations;

namespace MusicShelfMini.Web.Validation;

public class ReleaseYearAttribute : ValidationAttribute
{
    private readonly int _minYear;

    public ReleaseYearAttribute(int minYear)
    {
        _minYear = minYear;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not int year)
        {
            return new ValidationResult("Невалидна година.");
        }

        var currentYear = DateTime.Now.Year;

        if (year < _minYear || year > currentYear)
        {
            return new ValidationResult(
                $"Годината трябва да е между {_minYear} и {currentYear}.");
        }

        return ValidationResult.Success;
    }
}