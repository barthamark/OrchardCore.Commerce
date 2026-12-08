using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce;

public class Permissions : AdminPermissionBase
{
    public static readonly Permission ManageCurrencySettings =
        new(nameof(ManageCurrencySettings), LocalizationSource.Create<Permissions>("Manage Currency Settings"));
    public static readonly Permission ManagePriceDisplaySettings =
        new(nameof(ManagePriceDisplaySettings), LocalizationSource.Create<Permissions>("Manage Price Display Settings"));
    public static readonly Permission ManageRegionSettings =
        new(nameof(ManageRegionSettings), LocalizationSource.Create<Permissions>("Manage Region Settings"));

    private static readonly IReadOnlyList<Permission> _adminPermissions =
    [
        ManageCurrencySettings,
        ManageRegionSettings,
        ManagePriceDisplaySettings,
    ];

    protected override IEnumerable<Permission> AdminPermissions => _adminPermissions;
}
