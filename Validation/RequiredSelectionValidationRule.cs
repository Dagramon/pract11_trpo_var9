using System.Globalization;
using System.Windows.Controls;

namespace pract11_trpo_var9.Validation;

public sealed class RequiredSelectionValidationRule : ValidationRule
{
    public string ErrorMessage { get; set; } = "Выберите значение из списка";

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        if (value is null)
            return new ValidationResult(false, ErrorMessage);

        return ValidationResult.ValidResult;
    }
}
