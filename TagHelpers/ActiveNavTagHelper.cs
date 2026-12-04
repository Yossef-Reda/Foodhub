using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace FoodHub.TagHelpers;

// Custom Tag Helper: <a asp-controller="Restaurants" fh-active> → يضيف class="active" لو إحنا في نفس الصفحة
// HtmlTargetElement: يشتغل على <a> اللي عليها attribute اسمه fh-active بس
[HtmlTargetElement("a", Attributes = "fh-active")]
public class ActiveNavTagHelper : TagHelper
{
    // بنقرا نفس الـ attributes اللي بيقراها AnchorTagHelper (Tag Helpers كتير ينفع يقروا نفس الـ attribute)
    [HtmlAttributeName("asp-controller")]
    public string? Controller { get; set; }

    [HtmlAttributeName("asp-area")]
    public string? Area { get; set; }

    // الـ ViewContext بيتحقن تلقائي → منه نعرف الـ Route الحالي
    [ViewContext]
    [HtmlAttributeNotBound]
    public ViewContext ViewContext { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.Attributes.RemoveAll("fh-active");      // متطلعش في الـ HTML النهائي

        var values = ViewContext.RouteData.Values;
        var currentController = values["controller"]?.ToString();
        var currentArea = values["area"]?.ToString() ?? "";

        var sameController = string.Equals(Controller, currentController, StringComparison.OrdinalIgnoreCase);
        var sameArea = string.Equals(Area ?? "", currentArea, StringComparison.OrdinalIgnoreCase);

        if (sameController && sameArea)
        {
            var existing = output.Attributes["class"]?.Value?.ToString();
            output.Attributes.SetAttribute("class", $"{existing} active".Trim());
            output.Attributes.SetAttribute("aria-current", "page");
        }
    }
}
