using Microsoft.AspNetCore.Razor.TagHelpers;
namespace HRMS.Web;

[HtmlTargetElement("form", Attributes = "method")]
public class SubmissionTagHelper : TagHelper
{
    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (string.Equals(context.AllAttributes["method"].Value.ToString(), "post", StringComparison.OrdinalIgnoreCase))
            output.PostContent.AppendHtml($"<input type=\"hidden\" name=\"RequestId\" value=\"{Guid.NewGuid()}\"/>");
    }
}
