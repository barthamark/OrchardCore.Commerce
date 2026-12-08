using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Payment.Endpoints.Permissions;

public class ApiPermissions : AdminPermissionBase
{
    public static readonly Permission CommerceApiPayment =
        new(nameof(CommerceApiPayment), LocalizationSource.Create<ApiPermissions>("Access Commerce Payment APIs"));

    private static readonly IReadOnlyList<Permission> _adminPermissions = [CommerceApiPayment];
    protected override IEnumerable<Permission> AdminPermissions => _adminPermissions;
}
