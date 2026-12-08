using Lombiq.HelpfulLibraries.OrchardCore.Users;
using OrchardCore.Localization;
using OrchardCore.Security.Permissions;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Endpoints.Permissions;

public class ApiPermissions : AdminPermissionBase
{
    public static readonly Permission CommerceApi =
        new(nameof(CommerceApi), LocalizationSource.Create<ApiPermissions>("Access Commerce APIs"));
    public static readonly Permission CommerceShoppingCartApi =
        new(
            nameof(CommerceShoppingCartApi),
            LocalizationSource.Create<ApiPermissions>("Access Commerce Shopping Cart APIs"));
    public static readonly Permission CommerceOrderApi =
        new(nameof(CommerceOrderApi), LocalizationSource.Create<ApiPermissions>("Access Commerce Order APIs"));

    private static readonly IReadOnlyList<Permission> _adminPermissions =
    [
        CommerceApi,
        CommerceShoppingCartApi,
        CommerceOrderApi
    ];

    protected override IEnumerable<Permission> AdminPermissions => _adminPermissions;
}
