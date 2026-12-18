using System.Globalization;
using System.Windows.Controls;

namespace pract11_trpo_var9.Validation;

public sealed class RequiredTextValidationRule : ValidationRule
{
    public int MaxLength { get; set; } = 100;

    public string RequiredMessage { get; set; } = "Поле обязательно для заполнения";

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string text = (value as string ?? string.Empty).Trim();

        if (text.Length == 0)
            return new ValidationResult(false, RequiredMessage);

        if (text.Length > MaxLength)
            return new ValidationResult(false, $"Текст не должен превышать {MaxLength} символов");

        return ValidationResult.ValidResult;
    }
}
