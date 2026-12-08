using Microsoft.Extensions.DependencyInjection;
using OrchardCore.Commerce.Abstractions;
using OrchardCore.Commerce.Models;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.Services;
using System.Linq;
using System.Threading.Tasks;
using Xunit;
using static OrchardCore.Commerce.MoneyDataType.Currency;

namespace OrchardCore.Commerce.Tests;

public class PromotionServiceRegistrationTests
{
    [Fact]
    public void CoreFeatureShouldRegisterPromotionService()
    {
        // OrderLineItemService (and through it the OrderPart display driver) depends on IPromotionService, so the core
        // feature must register it even when the Promotion feature is disabled.
        var services = new ServiceCollection();
        new Startup().ConfigureServices(services);

        var descriptor = Assert.Single(services, service => service.ServiceType == typeof(IPromotionService));
        Assert.Equal(typeof(PromotionService), descriptor.ImplementationType);
    }

    [Fact]
    public void PromotionFeatureShouldNotRegisterPromotionServiceAgain()
    {
        var services = new ServiceCollection();
        new PromotionStartup().ConfigureServices(services);

        Assert.DoesNotContain(services, service => service.ServiceType == typeof(IPromotionService));
    }

    [Fact]
    public async Task PromotionServiceWithoutProvidersShouldNotChangeAnything()
    {
        var promotionService = new PromotionService([]);
        var unitPrice = new Amount(10, UsDollar);
        var context = new PromotionAndTaxProviderContext(
            [new PromotionAndTaxProviderContextLineItem(Content: null, unitPrice, Quantity: 2, [])],
            [unitPrice * 2],
            ShippingAddress: null,
            BillingAddress: null);

        Assert.False(await promotionService.IsThereAnyApplicableProviderAsync(context));
        Assert.Same(context, await promotionService.AddPromotionsAsync(context));
        Assert.Equal(unitPrice * 2, context.Items.Single().Subtotal);
    }
}
