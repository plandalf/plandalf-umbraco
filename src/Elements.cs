using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Configuration;

namespace Plandalf.Umbraco;

internal static class Settings
{
    internal static string Host(IConfiguration configuration)
    {
        var host = (configuration["Plandalf:Host"] ?? "admin.plandalf.dev").Trim().ToLowerInvariant();
        if (host.Length > 253 || !Regex.IsMatch(host, @"\A(?:[a-z0-9](?:[a-z0-9-]{0,61}[a-z0-9])?\.)+plandalf\.dev\z"))
            throw new InvalidOperationException("Plandalf:Host must be a subdomain of plandalf.dev.");
        return host;
    }
}

[HtmlTargetElement("plandalf-buy")]
[HtmlTargetElement("plandalf-checkout")]
[HtmlTargetElement("plandalf-timer")]
public sealed class PlandalfTagHelper(IConfiguration configuration, IHttpContextAccessor accessor) : TagHelper
{
    public string? Slug { get; set; }
    public string? Label { get; set; }
    public string? Mode { get; set; }
    public string? Frame { get; set; }
    public string? Size { get; set; }
    public string? ApplyPromo { get; set; }
    public string? Class { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        if (string.IsNullOrWhiteSpace(Slug))
        {
            output.SuppressOutput();
            return;
        }

        _ = Settings.Host(configuration);
        accessor.HttpContext!.Items[typeof(PlandalfTagHelper)] = true;
        output.Attributes.Clear();
        output.TagMode = TagMode.StartTagAndEndTag;
        output.TagName = "div";
        output.Content.Clear();
        void Set(string name, string? value)
        {
            if (!string.IsNullOrWhiteSpace(value)) output.Attributes.SetAttribute(name, value.Trim());
        }

        if (context.TagName == "plandalf-timer")
        {
            Set("data-plandalf-promo", Slug);
            Set("data-plandalf-frame", Frame is "bar" or "banner" ? Frame : "inline");
            return;
        }

        var mode = Mode is "live" or "test" ? Mode : configuration["Plandalf:Mode"] ?? "live";
        if (mode is not ("live" or "test")) throw new InvalidOperationException("Use live or test for Plandalf:Mode.");
        if (context.TagName == "plandalf-buy")
        {
            output.TagName = "button";
            Set("type", "button");
            Set("class", string.IsNullOrWhiteSpace(Class) ? "button" : Class);
            Set("data-plandalf-present", Slug);
            Set("data-plandalf-mode", mode);
            Set("data-plandalf-frame", Frame is "slideout" or "bottom" or "fullscreen" ? Frame : "modal");
            Set("data-plandalf-size", Size);
            Set("data-plandalf-apply-promo", ApplyPromo);
            output.Content.SetContent(string.IsNullOrWhiteSpace(Label) ? "Buy now" : Label);
        }
        else
        {
            Set("data-plandalf-mount", Slug);
            Set("data-plandalf-mode", mode);
        }
    }
}
