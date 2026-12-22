# Plandalf for Umbraco

Add a Buy button, an inline Checkout or a Deadline timer to a Razor page or a Block List. The seller needs a Plandalf account. Free for your first $2k in sales.

## Install

Download `Plandalf.Umbraco.1.0.0.nupkg` from the [latest release](https://github.com/plandalf/plandalf-umbraco/releases/latest) into a `packages` folder in your Umbraco web project. Run these in the project folder, then restart the app.

```sh
dotnet nuget add source "$PWD/packages" --name Plandalf
dotnet add package Plandalf.Umbraco
```

The setup guide with screenshots is at [plandalf.com/docs/websites/umbraco](https://plandalf.com/docs/websites/umbraco).

The package targets Umbraco 17.9 through 19. The SQLite demo was tested on 17.9.0.

Keep the standard MVC tag helpers enabled in the Razor layout containing the HTML body. Add the second line to `Views/_ViewImports.cshtml` to use the Plandalf tags directly.

```razor
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
@addTagHelper *, Plandalf.Umbraco
```

## Configure

These are the defaults in `appsettings.json`. Set Mode to `test` while checking your page. **Deadline timers need your own shop host**, for example `acme.plandalf.dev`. Enter only a hostname under `plandalf.dev`, without a scheme, port or path.

```json
{
  "Plandalf": {
    "Host": "admin.plandalf.dev",
    "Mode": "live",
    "Sitewide": false
  }
}
```

## Place an element

For a Block List, add the installed Plandalf element types you want to the allowed blocks in your Block List data type. Use the standard Block List renderer. Choose a block on a page, enter its slug, then fill in the optional fields. Match the CSS class to your theme. The button defaults to `button` and the text to “Buy now”.

For a Razor view, replace these example slugs with your own.

```razor
<plandalf-buy slug="course" label="Buy course" class="btn btn-primary" frame="slideout" />
<plandalf-checkout slug="course" mode="test" />
<plandalf-timer slug="spring" frame="bar" />
```

- Use `live` or `test` on either Checkout element to override the site mode.
- Button frames are `modal` (default), `slideout`, `bottom` and `fullscreen`. Optional attributes include `size` and `apply-promo` (a Deadline timer slug).
- Deadline timer frames are `inline` (default), `bar` and `banner`.

## Browser requests

On pages with an element, the browser loads one async script from `https://<host>/js/plandalf-sdk.js` at the end of the body. The SDK handles interactions and can make further requests to Plandalf. Sitewide loads it on every page with the MVC body helper, including pages without elements. The integration makes no server requests to Plandalf and stores no account details or API keys.

Allow the configured script origin under your site's content security policy. The package leaves headers unchanged. Refresh cached pages after changing settings. If you cache individual rendered blocks outside the page render, use Sitewide so a cache hit still gets the script.

## Test before you sell

Test needs your site's address in Plandalf under **Settings → Advanced → Test domains**, and a Stripe test account. Without both, buyers get a live checkout even when the mode is Test. Look for the yellow **Test mode** strip before you pay with a test card. See [Test mode](https://plandalf.com/docs/get-started/test-mode).

## Development

Use the .NET 10 SDK. Run `./test.sh` for rendering and formatting checks and `dotnet pack src -c Release` for the NuGet package. On the local machine with the installed sandbox, run `./sandbox.sh` and visit http://127.0.0.1:51387/demo or /demo?empty.

MIT licence. See LICENSE.
