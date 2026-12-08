using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.Localization;
using System.Collections.Generic;

namespace OrchardCore.Commerce.Abstractions.Helpers;

public static class LocalizationHelpers
{
    // The header names are configured in HeadersDisplayNamesOptions, so these helpers only forward them.
    [SkipLocalizationExtraction]
    public static IList<LocalizedHtmlString> GetLocalizedShoppingCartHeaders(
        IHtmlLocalizer<HeadersDisplayNamesOptions> htmlLocalizer,
        HeadersDisplayNamesOptions options) =>
    [
        htmlLocalizer[options.Product],
        htmlLocalizer[options.Quantity],
        htmlLocalizer[options.Price],
        htmlLocalizer[options.Action],
    ];

    /// <summary>
    /// Gets the localized string for Net Price.
    /// </summary>
    [SkipLocalizationExtraction]
    public static LocalizedHtmlString GetLocalizedNetPriceName(
        IHtmlLocalizer<HeadersDisplayNamesOptions> htmlLocalizer,
        HeadersDisplayNamesOptions options) =>
        htmlLocalizer[options.NetPrice];

    /// <summary>
    /// Gets the localized string for Gross Price.
    /// </summary>
    [SkipLocalizationExtraction]
    public static LocalizedHtmlString GetLocalizedGrossPriceName(
        IHtmlLocalizer<HeadersDisplayNamesOptions> htmlLocalizer,
        HeadersDisplayNamesOptions options) =>
        htmlLocalizer[options.GrossPrice];

    /// <summary>
    /// Formats and localizes the <paramref name="priceName"/> and displays it next to the <paramref name="amount"/>
    /// (e.g., "Net Price: $10.00").
    /// </summary>
    public static LocalizedHtmlString FormatPriceWithLabel(
        IHtmlLocalizer<HeadersDisplayNamesOptions> htmlLocalizer,
        string priceName,
        object amount)
    {
        // The price name is forwarded from the caller, which takes it from HeadersDisplayNamesOptions.
#pragma warning disable OCLOC104
        var localizedPriceName = htmlLocalizer[priceName];
#pragma warning restore OCLOC104

        return htmlLocalizer["{0}: {1}", localizedPriceName, amount];
    }
}
