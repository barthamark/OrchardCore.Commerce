using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Tax.Permissions;

public class TaxRatePermissions : AdminPermissionBase
{
    public static readonly Permission ManageCustomTaxRates =
        new(nameof(ManageCustomTaxRates), LocalizationSource.Create<TaxRatePermissions>("Manage Custom Tax Rates"));
    public static readonly Permission ManageTaxSettings =
        new(nameof(ManageTaxSettings), LocalizationSource.Create<TaxRatePermissions>("Manage Tax Settings"));

    protected override IEnumerable<Permission> AdminPermissions { get; } = [ManageCustomTaxRates, ManageTaxSettings];
}
