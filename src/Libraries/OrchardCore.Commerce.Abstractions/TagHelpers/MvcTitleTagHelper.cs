using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display;
using OrchardCore.DisplayManagement;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using static OrchardCore.Commerce.Abstractions.Constants.ContentTypes;

namespace OrchardCore.Commerce.Abstractions.TagHelpers;

[HtmlTargetElement("mvc-title", Attributes = "text")]
public class MvcTitleTagHelper : TagHelper
{
    private readonly IContentItemDisplayManager _contentItemDisplayManager;
    private readonly IDisplayHelper _displayHelper;

    [HtmlAttributeName("text")]
    public IHtmlContent Text { get; set; }
    public MvcTitleTagHelper(IContentItemDisplayManager contentItemDisplayManager, IDisplayHelper displayHelper)
    {
        _contentItemDisplayManager = contentItemDisplayManager;
        _displayHelper = displayHelper;
    }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        var stringBuilder = new StringBuilder();
        await using (var writer = new StringWriter(stringBuilder)) Text.WriteTo(writer, NullHtmlEncoder.Default);

        // The item is never stored, but content handlers expect every content item to have an ID (e.g. the Autoroute
        // handler throws when the item's metadata is requested), so it gets a new one.
        var header = new ContentItem
        {
            ContentItemId = IdGenerator.GenerateId(),
            ContentType = MvcTitle,
            DisplayText = stringBuilder.ToString(),
        };
        var shape = await _contentItemDisplayManager.BuildDisplayAsync(header, updater: null);
        var content = await _displayHelper.ShapeExecuteAsync(shape);

        output.TagName = null;
        output.TagMode = TagMode.StartTagAndEndTag;
        output.PostContent.SetHtmlContent(content);
    }
}
