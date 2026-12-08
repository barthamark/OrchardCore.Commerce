using Moq;
using Moq.AutoMock;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Abstractions.Models;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.ProductAttributeValues;
using OrchardCore.Commerce.Services;
using OrchardCore.Commerce.ViewModels;
using OrchardCore.ContentManagement;
using Shouldly;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace OrchardCore.Commerce.Tests;

public class SerializationTests
{
    [Fact]
    public async Task ShoppingCartSerializesAndDeserializes()
    {
        var cart = new ShoppingCart(
            new ShoppingCartItem(2, "product-1", prices:
            [
                new PrioritizedPrice(0, new Amount(10, Currency.Euro)),
                new PrioritizedPrice(1, new Amount(7, Currency.UsDollar)),
            ]),
            new ShoppingCartItem(
                1,
                "product-2",
                [
                    new BooleanProductAttributeValue("ProductPart3.attr1", value: true),
                    new NumericProductAttributeValue("ProductPart3.attr3", 42.0M),
                ],
                [new PrioritizedPrice(0, new Amount(12, Currency.UsDollar))]));

        var serializer = new AutoMocker().CreateShoppingCartSerializerInstance();
        var serialized = await serializer.SerializeAsync(cart);
        var result = await serializer.DeserializeAndVerifyAsync(serialized);
        var deserialized = result.ShoppingCart;

        result.HasChanged.ShouldBeFalse();
        result.IsEmpty.ShouldBeFalse();

        deserialized.Count.ShouldBe(cart.Count);
        deserialized.ItemCount.ShouldBe(cart.ItemCount);

        deserialized.Items.ShouldBe(cart.Items);
    }

    [Fact]
    public async Task ParsingCartWithMissingProductShouldDropThatLine()
    {
        // Only "product-1" exists, e.g. "deleted-product" was deleted while the cart page was open.
        var productService = new Mock<IProductService>();
        productService
            .Setup(service => service.GetProductsAsync(It.IsAny<IEnumerable<string>>()))
            .ReturnsAsync((IEnumerable<string> skus) => skus
                .Where(sku => sku == "product-1")
                .Select(sku => new ProductPart { Sku = sku, ContentItem = new ContentItem { ContentType = "Product" } })
                .ToList());

        var mocker = new AutoMocker();
        mocker.UseCommerceFakes();
        mocker.UseProductAttributeProvider();
        mocker.Use(productService.Object);
        var serializer = mocker.CreateInstance<ShoppingCartSerializer>();

        var update = new ShoppingCartUpdateModel();
        update.Lines.Add(new ShoppingCartLineUpdateModel { Quantity = 2, ProductSku = "product-1" });
        update.Lines.Add(new ShoppingCartLineUpdateModel { Quantity = 1, ProductSku = "deleted-product" });

        var cart = await serializer.ParseCartAsync(update);

        cart.Items.Select(item => (item.ProductSku, item.Quantity)).ShouldBe([("product-1", 2)]);
    }
}
