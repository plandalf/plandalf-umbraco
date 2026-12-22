using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.Configuration;
using Plandalf.Umbraco;

var config = new ConfigurationBuilder().AddInMemoryCollection().Build();
var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext() };
var sdk = new SdkComponent(config, accessor);
var count = 0;

void Check(bool result, string message)
{
    if (!result) throw new Exception(message);
    count++;
}

TagHelperContext Context(string tag) => new(tag, new(), new Dictionary<object, object>(), "test");

async Task<string> Render(string tag, string slug = "book", string? frame = null, string? mode = null)
{
    var output = new TagHelperOutput(tag, new(), (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
    if (tag == "body") await sdk.ProcessAsync(Context(tag), output);
    else
    {
        var helper = new PlandalfTagHelper(config, accessor) { Slug = slug, Frame = frame, Mode = mode };
        if (slug.Contains('"')) helper.Label = helper.Class = helper.ApplyPromo = helper.Size = slug;
        helper.Process(Context(tag), output);
    }
    using var writer = new StringWriter();
    output.WriteTo(writer, HtmlEncoder.Default);
    return writer.ToString();
}

Check(await Render("plandalf-buy", " ") == "", "blank slug");
Check(await Render("body") == "<body></body>", "unused page");
Check(await Render("plandalf-buy") == "<button type=\"button\" class=\"button\" data-plandalf-present=\"book\" data-plandalf-mode=\"live\" data-plandalf-frame=\"modal\">Buy now</button>", "defaults");
config["Plandalf:Mode"] = "test";
Check((await Render("plandalf-checkout", mode: "invalid")).Contains("mode=\"test\""), "fallback");
Check((await Render("plandalf-checkout", mode: "live")).Contains("mode=\"live\""), "override");
foreach (var frame in new[] { "modal", "slideout", "bottom", "fullscreen" })
    Check((await Render("plandalf-buy", frame: frame)).Contains($"frame=\"{frame}\""), frame);
foreach (var frame in new[] { "inline", "bar", "banner" })
    Check(await Render("plandalf-timer", frame: frame) == $"<div data-plandalf-promo=\"book\" data-plandalf-frame=\"{frame}\"></div>", frame);
Check((await Render("plandalf-timer", frame: "modal")).Contains("frame=\"inline\""), "timer fallback");
Check((await Render("plandalf-buy", frame: "embedded")).Contains("frame=\"modal\""), "button fallback");
Check((await Render("plandalf-buy", "\"<x>")).Split("&quot;&lt;x&gt;").Length == 6, "escaping");
Check((await Render("body")).Contains("<script async src=\"https://admin.plandalf.dev/js/plandalf-sdk.js\"></script>"), "script");
Check(!(await Render("body")).Contains("script"), "duplicate");
accessor.HttpContext = new DefaultHttpContext();
config["Plandalf:Sitewide"] = "true";
config["Plandalf:Host"] = " My-shop.plandalf.dev ";
Check((await Render("body")).Contains("https://my-shop.plandalf.dev/"), "sitewide");
foreach (var host in new[] { "plandalf.dev", "a.plandalf.dev.evil", "evil@admin.plandalf.dev", "-x.plandalf.dev", "x..plandalf.dev", "a/b.plandalf.dev", "foo.plandalf.dev:80" })
{
    config["Plandalf:Host"] = host;
    try { await Render("plandalf-buy"); throw new Exception(host); }
    catch (InvalidOperationException) { count++; }
}
Console.WriteLine($"{count} checks passed");
