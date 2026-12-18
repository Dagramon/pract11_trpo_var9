using System.Globalization;
using System.Windows.Controls;

namespace pract11_trpo_var9.Validation;

public sealed class DurationValidationRule : ValidationRule
{
    public int Min { get; set; } = 1;

    public int Max { get; set; } = 100000;

    public override ValidationResult Validate(object value, CultureInfo cultureInfo)
    {
        string text = (value as string ?? string.Empty).Trim();

        if (text.Length == 0)
            return new ValidationResult(false, "Введите продолжительность в минутах");

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int minutes))
            return new ValidationResult(false, "Продолжительность должна быть целым числом");

        if (minutes < Min || minutes > Max)
            return new ValidationResult(false, $"Продолжительность должна быть от {Min} до {Max} минут");

        return ValidationResult.ValidResult;
    }
}
