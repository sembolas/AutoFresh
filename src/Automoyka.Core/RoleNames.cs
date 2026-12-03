namespace Automoyka.Core;

/// <summary>
/// Наименования ролей, используемые при инициализации базы данных и проверке прав (ТЗ 4.2.2).
/// Хранятся в Core, так как матрица прав опирается именно на эти значения.
/// </summary>
public static class RoleNames
{
    public const string Administrator = "Администратор";
    public const string Operator = "Оператор";
    public const string Manager = "Руководитель";
}
