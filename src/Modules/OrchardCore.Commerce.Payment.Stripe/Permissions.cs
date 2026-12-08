using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Payment.Stripe;

public class Permissions : AdminPermissionBase
{
    public static readonly Permission ManageStripeApiSettings =
        new(nameof(ManageStripeApiSettings), LocalizationSource.Create<Permissions>("Manage Stripe API Settings"));

    private static readonly IReadOnlyList<Permission> _adminPermissions = [ManageStripeApiSettings];

    protected override IEnumerable<Permission> AdminPermissions => _adminPermissions;
}
