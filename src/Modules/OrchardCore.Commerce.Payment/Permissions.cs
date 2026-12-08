using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Payment;

public class Permissions : AdminPermissionBase
{
    public static readonly Permission ManageOrders =
        new(nameof(ManageOrders), LocalizationSource.Create<Permissions>("Manage Orders"));
    public static readonly Permission Checkout =
        new(nameof(Checkout), LocalizationSource.Create<Permissions>("Ability to checkout"));
    public static readonly Permission ManageAddressDisplaySettings =
        new(nameof(ManageAddressDisplaySettings), LocalizationSource.Create<Permissions>("Manage Address Settings"));

    private static readonly IReadOnlyList<Permission> _adminPermissions = [ManageOrders, Checkout, ManageAddressDisplaySettings];

    protected override IEnumerable<Permission> AdminPermissions => _adminPermissions;
}
