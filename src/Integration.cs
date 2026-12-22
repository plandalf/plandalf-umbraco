using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Infrastructure.Packaging;

namespace Plandalf.Umbraco;

public sealed class PlandalfMigration : AutomaticPackageMigrationPlan
{
    public PlandalfMigration() : base("Plandalf") { }
}

public sealed class PlandalfComposer : IComposer
{
    public void Compose(IUmbracoBuilder builder)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddScoped<ITagHelperComponent, SdkComponent>();
    }
}

public sealed class SdkComponent(IConfiguration configuration, IHttpContextAccessor accessor) : TagHelperComponent
{
    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
    {
        if (!string.Equals(output.TagName, "body", StringComparison.OrdinalIgnoreCase)) return;

        // Razor can defer evaluation of child helpers until the body is written.
        await output.GetChildContentAsync();
        var items = accessor.HttpContext!.Items;
        if (items.ContainsKey(typeof(SdkComponent))) return;
        if (!configuration.GetValue<bool>("Plandalf:Sitewide") && !items.ContainsKey(typeof(PlandalfTagHelper))) return;

        items[typeof(SdkComponent)] = true;
        output.PostContent.AppendHtml($"<script async src=\"https://{Settings.Host(configuration)}/js/plandalf-sdk.js\"></script>");
    }
}
