# Canvas

Shared Blazor UI: design tokens, accessible components and RTL-safe styles.

## Install

```bash
dotnet add package Canvas
```

Requires .NET 10. Packages are published to GitHub Packages, so the feed needs signing in: set `GITHUB_USER` and `GITHUB_TOKEN` (a personal access token with `read:packages`) and use the `nuget.config` in this repository as a template. It is a Razor class library for Blazor.

## Quick start

Reference the stylesheet once, in `App.razor` (or `index.html`):

```html
<link rel="stylesheet" href="_content/Canvas/canvas.css" />
```

Then use the components (add `@using Canvas` to `_Imports.razor`):

```razor
<Field Id="email" Label="Email" Hint="We only use it to sign you in." Errors="@errors">
    <input id="email" type="email" @bind="email" />
</Field>

<Button Variant="ButtonVariant.Primary" IconName="check" Busy="@saving" OnClick="Save">Save</Button>
<Badge Tone="Tone.Positive">Paid</Badge>
<Alert Tone="Tone.Negative">The invoice could not be sent.</Alert>
```

Retheme a brand or tenant by overriding tokens on `:root`, or at run time:

```razor
<CanvasTheme Tokens="@(new Dictionary<string, string> { ["--brand"] = "#6b2fa0" })" />
```

## Details

- **Styles:** reference `_content/Canvas/canvas.css`. Tokens (`--brand`, `--surface`, `--ink`, spacing, radii, shadows, fonts) have
  light and dark values (`data-theme="dark"`, or the system preference). Override them on `:root`, or per tenant with
  `<CanvasTheme Tokens="..." />`, which writes only known tokens with plain values.
- **Components:** `Icon` (decorative unless labelled; `IconSet.Register` adds a product's icons), `Button` (variants, an icon,
  busy state; icon-only buttons need a label), `Field` (label, hint and errors wired to `aria-describedby`), `Badge`, `Alert`
  (`role="alert"` for errors, `status` otherwise) and `DynamicForm` (custom fields from definitions, values as JSON).
- Class names start with `cv-`; layouts use logical properties, so right-to-left languages work unchanged.

## License

MIT. See [LICENSE](LICENSE).
