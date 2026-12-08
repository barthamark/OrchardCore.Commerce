using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Moq;
using OrchardCore.Commerce.Abstractions.TagHelpers;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display;
using OrchardCore.DisplayManagement;
using OrchardCore.DisplayManagement.ModelBinding;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using static OrchardCore.Commerce.Abstractions.Constants.ContentTypes;

namespace OrchardCore.Commerce.Tests;

public class MvcTitleTagHelperTests
{
    [Fact]
    public async Task DisplayedTitleItemShouldHaveContentItemId()
    {
        var displayedItems = new List<ContentItem>();

        var displayManager = new Mock<IContentItemDisplayManager>();
        displayManager
            .Setup(manager => manager.BuildDisplayAsync(
                It.IsAny<ContentItem>(),
                It.IsAny<IUpdateModel>(),
                It.IsAny<string>(),
                It.IsAny<string>()))
            .Callback<ContentItem, IUpdateModel, string, string>((item, _, _, _) => displayedItems.Add(item))
            .ReturnsAsync(Mock.Of<IShape>());

        var displayHelper = new Mock<IDisplayHelper>();
        displayHelper.Setup(helper => helper.ShapeExecuteAsync(It.IsAny<IShape>())).ReturnsAsync(HtmlString.Empty);

        var tagHelper = new MvcTitleTagHelper(displayManager.Object, displayHelper.Object)
        {
            Text = new HtmlString("Your Cart"),
        };

        await RenderAsync(tagHelper);
        await RenderAsync(tagHelper);

        Assert.Equal(2, displayedItems.Count);
        Assert.All(displayedItems, item =>
        {
            Assert.False(string.IsNullOrEmpty(item.ContentItemId));
            Assert.Equal(MvcTitle, item.ContentType);
            Assert.Equal("Your Cart", item.DisplayText);
        });
        Assert.NotEqual(displayedItems[0].ContentItemId, displayedItems[1].ContentItemId);
    }

    private static Task RenderAsync(MvcTitleTagHelper tagHelper) =>
        tagHelper.ProcessAsync(
            new TagHelperContext([], new Dictionary<object, object>(), "mvc-title"),
            new TagHelperOutput(
                "mvc-title",
                [],
                (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent())));
}
