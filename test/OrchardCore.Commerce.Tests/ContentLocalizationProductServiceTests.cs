using Moq;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.Services;
using OrchardCore.ContentLocalization.Models;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Metadata;
using OrchardCore.Localization.Models;
using OrchardCore.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using YesSql;

namespace OrchardCore.Commerce.Tests;

public class ContentLocalizationProductServiceTests
{
    private const string Shared = "SHARED";
    private const string Other = "OTHER";

    [Fact]
    public async Task LocalizationsSharingSkuShouldBeReturnedOnceEvenIfCountsMatch()
    {
        // A missing (e.g. deleted) SKU and two localizations of the same product: as many products as requested SKUs.
        var service = CreateService(
            [CreateProduct(Shared, "en-US"), CreateProduct(Shared, "hu-HU")],
            new LocalizationSettings { DefaultCulture = "hu-HU", SupportedCultures = ["hu-HU", "en-US"] });

        var products = (await service.GetProductsAsync(["DELETED", Shared])).ToList();

        var product = Assert.Single(products);
        Assert.Equal("hu-HU", product.ContentItem.GetMaybe<LocalizationPart>()?.Culture);
        Assert.Single(products.ToDictionary(part => part.Sku));
    }

    [Fact]
    public async Task LocalizationsSharingSkuShouldBeReturnedOnceWithoutLocalizationSettings()
    {
        var service = CreateService([CreateProduct(Shared, "en-US"), CreateProduct(Shared, "hu-HU")], settings: null);

        var products = (await service.GetProductsAsync(["DELETED", Shared])).ToList();

        Assert.Equal(Shared, Assert.Single(products).Sku);
    }

    [Fact]
    public async Task ProductsWithDistinctSkusShouldBeReturnedUnchanged()
    {
        var service = CreateService(
            [CreateProduct(Shared, "hu-HU"), CreateProduct(Other, "en-US")],
            new LocalizationSettings { DefaultCulture = "hu-HU", SupportedCultures = ["hu-HU", "en-US"] });

        var products = (await service.GetProductsAsync(["DELETED", Shared, Other])).ToList();

        Assert.Equal([Shared, Other], products.Select(part => part.Sku));
    }

    private static ProductPart CreateProduct(string sku, string culture)
    {
        var contentItem = new ContentItem { ContentType = "Product", ContentItemId = $"{sku}-{culture}" };
        contentItem.Alter<ProductPart>(part => part.Sku = sku);
        contentItem.Alter<LocalizationPart>(part => part.Culture = culture);

        return contentItem.Get<ProductPart>(nameof(ProductPart));
    }

    private static TestContentLocalizationProductService CreateService(
        IEnumerable<ProductPart> productsOfAllCultures,
        LocalizationSettings settings)
    {
        var site = new Mock<ISite>();
        site.Setup(model => model.TryGet(out settings)).Returns(settings != null);

        var siteService = new Mock<ISiteService>();
        siteService.Setup(service => service.GetSiteSettingsAsync()).ReturnsAsync(site.Object);

        return new TestContentLocalizationProductService(siteService.Object, productsOfAllCultures);
    }

    private sealed class TestContentLocalizationProductService : ContentLocalizationProductService
    {
        private readonly IEnumerable<ProductPart> _productsOfAllCultures;

        public TestContentLocalizationProductService(ISiteService siteService, IEnumerable<ProductPart> productsOfAllCultures)
            : base(
                siteService,
                Mock.Of<ISession>(),
                Mock.Of<IContentManager>(),
                Mock.Of<IContentDefinitionManager>(),
                Mock.Of<IProductAttributeService>(),
                new Lazy<IShoppingCartSerializer>(Mock.Of<IShoppingCartSerializer>)) =>
            _productsOfAllCultures = productsOfAllCultures;

        protected override Task<IEnumerable<ProductPart>> GetProductsOfAllCulturesAsync(IEnumerable<string> skus) =>
            Task.FromResult(_productsOfAllCultures);
    }
}
