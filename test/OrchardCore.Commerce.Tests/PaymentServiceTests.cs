using Lombiq.HelpfulLibraries.OrchardCore.DependencyInjection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Moq.AutoMock;
using OrchardCore.Commerce.Abstractions.Abstractions;
using OrchardCore.Commerce.Abstractions.Constants;
using OrchardCore.Commerce.Abstractions.Models;
using OrchardCore.Commerce.Abstractions.ViewModels;
using OrchardCore.Commerce.AddressDataType;
using OrchardCore.Commerce.MoneyDataType;
using OrchardCore.Commerce.Payment.Abstractions;
using OrchardCore.Commerce.Payment.Constants;
using OrchardCore.Commerce.Payment.Services;
using OrchardCore.Commerce.Payment.ViewModels;
using OrchardCore.ContentManagement;
using OrchardCore.DisplayManagement.ModelBinding;
using OrchardCore.Localization;
using OrchardCore.Users;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using static OrchardCore.Commerce.Abstractions.Constants.ContentTypes;
using static OrchardCore.Commerce.MoneyDataType.Currency;

namespace OrchardCore.Commerce.Tests;

public class PaymentServiceTests
{
    private const string ShoppingCartId = "cart";

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task NonFreeCartShouldNotBeCheckedOutWithoutPayment(bool mustBeFree)
    {
        var context = new PaymentServiceTestContext(new Amount(10, Euro), shouldIgnoreAddress: false);

        var result = await context.Service.CheckoutWithoutPaymentAsync(ShoppingCartId, mustBeFree);

        Assert.Equal(PaymentOperationStatus.NotFound, result.Status);
        context.ContentManager.Verify(
            manager => manager.CreateAsync(It.IsAny<ContentItem>(), It.IsAny<VersionOptions>()),
            Times.Never);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FreeCartShouldBeCheckedOutWithoutPayment(bool mustBeFree)
    {
        var context = new PaymentServiceTestContext(new Amount(0, Euro), shouldIgnoreAddress: false);

        var result = await context.Service.CheckoutWithoutPaymentAsync(ShoppingCartId, mustBeFree);

        context.AssertOrdered(result, FeatureIds.WithoutPaymentProvider);
    }

    [Fact]
    public async Task NonFreeCartShouldBeCheckedOutWithoutPaymentIfNoPaymentIsNecessary()
    {
        var context = new PaymentServiceTestContext(new Amount(10, Euro), shouldIgnoreAddress: true);

        var result = await context.Service.CheckoutWithoutPaymentAsync(ShoppingCartId, mustBeFree: false);

        context.AssertOrdered(result, FeatureIds.NoNecessaryPaymentProvider);
    }

    private sealed class PaymentServiceTestContext
    {
        public Mock<IContentManager> ContentManager { get; } = new();
        public Mock<IOrderEvents> OrderEvents { get; } = new();
        public PaymentService Service { get; }

        public PaymentServiceTestContext(Amount cartTotal, bool shouldIgnoreAddress)
        {
            var mocker = new AutoMocker();

            ContentManager
                .Setup(manager => manager.NewAsync(Order))
                .ReturnsAsync(() => new ContentItem { ContentType = Order });

            var services = mocker.GetMock<IOrchardServices<PaymentService>>();
            services.SetupGet(service => service.ContentManager).Returns(new Lazy<IContentManager>(ContentManager.Object));
            services.SetupGet(service => service.UserManager).Returns(new Lazy<UserManager<IUser>>(() => null));
            services
                .SetupGet(service => service.HttpContextAccessor)
                .Returns(new Lazy<IHttpContextAccessor>(Mock.Of<IHttpContextAccessor>()));
            services
                .SetupGet(service => service.HtmlLocalizer)
                .Returns(new Lazy<IHtmlLocalizer<PaymentService>>(
                    new HtmlLocalizer<PaymentService>(new NullHtmlLocalizerFactory())));
            services
                .SetupGet(service => service.Logger)
                .Returns(new Lazy<ILogger<PaymentService>>(NullLogger<PaymentService>.Instance));

            var cartViewModel = new ShoppingCartViewModel();
            cartViewModel.Totals.Add(cartTotal);

            var shoppingCartHelpers = mocker.GetMock<IShoppingCartHelpers>();
            shoppingCartHelpers.Setup(helpers => helpers.RetrieveAsync(ShoppingCartId)).ReturnsAsync(new ShoppingCart());
            shoppingCartHelpers
                .Setup(helpers => helpers.CreateShoppingCartViewModelAsync(
                    ShoppingCartId,
                    It.IsAny<Address>(),
                    It.IsAny<Address>()))
                .ReturnsAsync(cartViewModel);
            shoppingCartHelpers
                .Setup(helpers => helpers.CreateOrderLineItemsAsync(It.IsAny<ShoppingCart>()))
                .ReturnsAsync([]);

            mocker
                .GetMock<ICheckoutAddressService>()
                .Setup(service => service.ShouldIgnoreAddressAsync(It.IsAny<CheckoutViewModel>()))
                .ReturnsAsync(shouldIgnoreAddress);

            var updateModel = mocker.GetMock<IUpdateModel>();
            updateModel.SetupGet(model => model.ModelState).Returns(new ModelStateDictionary());
            mocker.GetMock<IUpdateModelAccessor>().SetupGet(accessor => accessor.ModelUpdater).Returns(updateModel.Object);

            mocker.Use<IEnumerable<IOrderEvents>>([OrderEvents.Object]);
            mocker.Use<IEnumerable<ICheckoutEvents>>([]);
            mocker.Use(new Lazy<IEnumerable<IPaymentProvider>>(() => []));

            Service = mocker.CreateInstance<PaymentService>();
        }

        public void AssertOrdered(PaymentOperationStatusViewModel result, string paymentProviderName)
        {
            Assert.Equal(PaymentOperationStatus.Succeeded, result.Status);

            var order = Assert.IsType<ContentItem>(result.Content);
            Assert.True(order.TryGet<OrderPart>(out var orderPart));
            Assert.Equal(OrderStatusCodes.Ordered, orderPart.Status.Text);

            ContentManager.Verify(manager => manager.CreateAsync(order, It.IsAny<VersionOptions>()), Times.Once);
            OrderEvents.Verify(events => events.FinalizeAsync(order, ShoppingCartId, paymentProviderName), Times.Once);
        }
    }
}
