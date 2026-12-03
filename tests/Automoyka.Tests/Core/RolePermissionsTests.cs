using Automoyka.Core;
using Automoyka.Core.Enums;

namespace Automoyka.Tests.Core;

/// <summary>
/// Проверка матрицы прав доступа (ТЗ 4.2.2, раздел 3 ТЗ) для трёх ролей.
/// </summary>
public class RolePermissionsTests
{
    [Theory]
    [InlineData(RoleNames.Administrator)]
    [InlineData(RoleNames.Operator)]
    [InlineData(RoleNames.Manager)]
    public void Known_Role_Has_NonEmpty_Permissions(string role)
    {
        Assert.True(RolePermissions.IsKnownRole(role));
        Assert.NotEmpty(RolePermissions.GetPermissions(role));
    }

    [Fact]
    public void Administrator_Has_Every_Permission()
    {
        foreach (AppPermission permission in Enum.GetValues<AppPermission>())
        {
            Assert.True(RolePermissions.HasPermission(RoleNames.Administrator, permission),
                $"Администратор должен иметь право {permission}.");
        }
    }

    [Theory]
    [InlineData(AppPermission.ViewClients)]
    [InlineData(AppPermission.ManageClients)]
    [InlineData(AppPermission.ViewCars)]
    [InlineData(AppPermission.ManageCars)]
    [InlineData(AppPermission.ViewServices)]
    [InlineData(AppPermission.ViewPosts)]
    [InlineData(AppPermission.ViewSchedule)]
    [InlineData(AppPermission.ManageBookings)]
    public void Operator_Has_Work_Permissions(AppPermission permission)
    {
        Assert.True(RolePermissions.HasPermission(RoleNames.Operator, permission));
    }

    [Theory]
    [InlineData(AppPermission.ViewReports)]
    [InlineData(AppPermission.ExportReports)]
    [InlineData(AppPermission.ManageServices)]
    [InlineData(AppPermission.ManagePosts)]
    [InlineData(AppPermission.ManageUsers)]
    [InlineData(AppPermission.ViewAuditLog)]
    public void Operator_Does_Not_Have_Admin_Or_Report_Permissions(AppPermission permission)
    {
        Assert.False(RolePermissions.HasPermission(RoleNames.Operator, permission));
    }

    [Theory]
    [InlineData(AppPermission.ViewReports)]
    [InlineData(AppPermission.ExportReports)]
    [InlineData(AppPermission.ViewClients)]
    [InlineData(AppPermission.ViewSchedule)]
    public void Manager_Has_Read_Permissions(AppPermission permission)
    {
        Assert.True(RolePermissions.HasPermission(RoleNames.Manager, permission));
    }

    [Theory]
    [InlineData(AppPermission.ManageClients)]
    [InlineData(AppPermission.ManageCars)]
    [InlineData(AppPermission.ManageBookings)]
    [InlineData(AppPermission.ManageServices)]
    [InlineData(AppPermission.ManagePosts)]
    [InlineData(AppPermission.ManageUsers)]
    [InlineData(AppPermission.ViewAuditLog)]
    public void Manager_Is_Read_Only(AppPermission permission)
    {
        Assert.False(RolePermissions.HasPermission(RoleNames.Manager, permission));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Гость")]
    public void Unknown_Or_Empty_Role_Has_No_Permissions(string? role)
    {
        Assert.False(RolePermissions.IsKnownRole(role));
        Assert.Empty(RolePermissions.GetPermissions(role));
    }

    [Fact]
    public void Permission_Lookup_Is_Case_Insensitive()
    {
        Assert.True(RolePermissions.HasPermission("администратор", AppPermission.ManageUsers));
        Assert.True(RolePermissions.HasPermission("РУКОВОДИТЕЛЬ", AppPermission.ViewReports));
    }
}
