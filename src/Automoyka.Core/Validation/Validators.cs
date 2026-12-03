using System.Text.RegularExpressions;

namespace Automoyka.Core.Validation;

/// <summary>
/// Правила проверки данных для клиентов и автомобилей (ТЗ 4.3: валидация).
/// </summary>
public static class Validators
{
    private const string PhonePattern = @"^[\+]?[0-9]{10,11}$";
    private const string PlatePattern = @"^[АВМНОРСТУХ][0-9]{3}[АВМНОРСТУХ]{2}$";

    /// <summary>Фамилия/имя не должно быть пустым и должно содержать только буквы и пробелы.</summary>
    public static string? ValidateName(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "Поле обязательно для заполнения.";

        if (!Regex.IsMatch(value, @"^[А-Яа-яЁёA-Za-z\s]{2,100}$"))
            return "Допускаются только буквы (русская/латинская раскладка) и пробелы (2–100 символов).";

        return null;
    }

    /// <summary>Телефон: 10–11 цифр, возможно с ведущим +.</summary>
    public static string? ValidatePhone(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "Поле обязательно для заполнения.";

        if (!Regex.IsMatch(value.Trim(), PhonePattern))
            return "Телефон должен содержать 10–11 цифр (допускается + в начале).";

        return null;
    }

    /// <summary>Госномер: буква-цифра×3-буква, например А123БВ.</summary>
    public static string? ValidatePlateNumber(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "Поле обязательно для заполнения.";

        if (!Regex.IsMatch(value.Trim(), PlatePattern, RegexOptions.IgnoreCase))
            return "Госномер должен соответствовать формату: буква + 3 цифры + 2 буквы (например А123БВ).";

        return null;
    }

    /// <summary>Цена не отрицательная.</summary>
    public static string? ValidatePrice(decimal? value)
    {
        if (value is null || value <= 0)
            return "Стоимость должна быть положительным числом.";
        return null;
    }

    /// <summary>Длительность в минутах — положительное число.</summary>
    public static string? ValidateDuration(int? value)
    {
        if (value is null || value <= 0)
            return "Длительность должна быть больше нуля.";
        return null;
    }
}
