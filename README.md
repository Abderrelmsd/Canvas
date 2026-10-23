# Canvas

Shared Blazor UI: design tokens, accessible components and RTL-safe styles.

- **Styles:** reference `_content/Canvas/canvas.css`. Tokens (`--brand`, `--surface`, `--ink`, spacing, radii, shadows, fonts) have
  light and dark values (`data-theme="dark"`, or the system preference). Override them on `:root`, or per tenant with
  `<CanvasTheme Tokens="..." />`, which writes only known tokens with plain values.
- **Components:** `Icon` (decorative unless labelled; `IconSet.Register` adds a product's icons), `Button` (variants, an icon,
  busy state; icon-only buttons need a label), `Field` (label, hint and errors wired to `aria-describedby`), `Badge`, `Alert`
  (`role="alert"` for errors, `status` otherwise) and `DynamicForm` (custom fields from definitions, values as JSON).
- Class names start with `cv-`; layouts use logical properties, so right-to-left languages work unchanged.
