using System.Text.Json.Nodes;
using Bunit;
using Canvas.Components;

namespace Canvas.Tests;

public sealed class CanvasTests : BunitContext
{
    [Fact]
    public void Icons_are_decorative_unless_labelled_and_fall_back_when_unknown()
    {
        var decorative = Render<Icon>(p => p.Add(i => i.Name, "home"));
        Assert.Equal("true", decorative.Find("svg").GetAttribute("aria-hidden"));

        var labelled = Render<Icon>(p => p.Add(i => i.Name, "nope").Add(i => i.Label, "Page"));
        Assert.Equal("img", labelled.Find("svg").GetAttribute("role"));
        Assert.Equal(IconSet.Get("page")[0], labelled.Find("path").GetAttribute("d"));
    }

    [Fact]
    public void Products_register_their_own_icons()
    {
        IconSet.Register("ledger-test", "M1 1h2");
        Assert.Equal("M1 1h2", Render<Icon>(p => p.Add(i => i.Name, "ledger-test")).Find("path").GetAttribute("d"));
    }

    [Fact]
    public void Buttons_render_variants_busy_state_and_need_a_label_without_text()
    {
        var clicked = 0;
        var button = Render<Button>(p => p.Add(b => b.Variant, ButtonVariant.Primary).Add(b => b.OnClick, () => clicked++).AddChildContent("Save"));
        Assert.Contains("cv-btn--primary", button.Find("button").ClassName);
        button.Find("button").Click();
        Assert.Equal(1, clicked);

        var busy = Render<Button>(p => p.Add(b => b.Busy, true).AddChildContent("Save"));
        Assert.True(busy.Find("button").HasAttribute("disabled"));
        Assert.Equal("true", busy.Find("button").GetAttribute("aria-busy"));

        Assert.Throws<InvalidOperationException>(() => Render<Button>(p => p.Add(b => b.IconName, "close")));
        Assert.Equal("Close", Render<Button>(p => p.Add(b => b.IconName, "close").Add(b => b.Label, "Close")).Find("button").GetAttribute("aria-label"));
    }

    [Fact]
    public void Alerts_interrupt_only_for_errors()
    {
        Assert.Equal("alert", Render<Alert>(p => p.Add(a => a.Tone, Tone.Negative)).Find("div").GetAttribute("role"));
        Assert.Equal("status", Render<Alert>(p => p.Add(a => a.Tone, Tone.Positive)).Find("div").GetAttribute("role"));
    }

    [Fact]
    public void Dynamic_form_labels_fields_reports_values_and_wires_errors()
    {
        JsonObject? reported = null;
        var form = Render<DynamicForm>(p => p
            .Add(f => f.Fields,
            [
                new FormField("region", "Choice", new Dictionary<string, string> { ["en"] = "Region", ["et"] = "Piirkond" }) { Choices = ["north", "south"], SortOrder = 2 },
                new FormField("seats", "Number", new Dictionary<string, string> { ["en"] = "Seats" }) { Required = true, SortOrder = 1, Hint = "Whole seats" },
                new FormField("rate", "Decimal", new Dictionary<string, string> { ["en"] = "Rate" }) { SortOrder = 3 },
                new FormField("old", "Text", new Dictionary<string, string> { ["en"] = "Old" }) { Hidden = true },
            ])
            .Add(f => f.CultureName, "et-EE")
            .Add(f => f.Errors, new Dictionary<string, string[]> { ["customFields.seats"] = ["Required"] })
            .Add(f => f.ValuesChanged, v => reported = v));

        Assert.Equal(["Seats *", "Piirkond", "Rate"], form.FindAll("label").Select(l => l.TextContent));
        var seats = form.Find("#cf-seats");
        Assert.Equal("true", seats.GetAttribute("aria-invalid"));
        Assert.Equal("cf-seats-hint cf-seats-error", seats.GetAttribute("aria-describedby"));
        Assert.Equal("alert", form.Find("#cf-seats-error").GetAttribute("role"));

        seats.Change("12");
        Assert.Equal(12L, reported!["seats"]!.GetValue<long>());
        form.Find("#cf-rate").Change("1,5");
        Assert.Equal("1.5", reported!["rate"]!.GetValue<string>());
        form.Find("#cf-region").Change("north");
        Assert.Equal("north", reported!["region"]!.GetValue<string>());
        form.Find("#cf-rate").Change("");
        Assert.False(reported!.ContainsKey("rate"));
        Assert.Empty(form.FindAll("#cf-old"));
    }

    [Fact]
    public void Theme_writes_only_known_tokens_with_plain_values()
    {
        var css = ThemeCss.Build(
            new Dictionary<string, string> { ["brand"] = "#7a2e8c", ["ink"] = "red; } body { display:none", ["unknown"] = "#fff" },
            new Dictionary<string, string> { ["brand"] = "rgb(200, 150, 220)" });

        Assert.Equal(":root { --brand: #7a2e8c; }:root[data-theme=\"dark\"] { --brand: rgb(200, 150, 220); }@media (prefers-color-scheme: dark) {:root:not([data-theme=\"light\"]) { --brand: rgb(200, 150, 220); }}", css);
        Assert.Null(ThemeCss.Build(new Dictionary<string, string> { ["ink"] = "url(javascript:x)" }));
        Assert.Contains("--brand: #7a2e8c;", Render<CanvasTheme>(p => p.Add(t => t.Tokens, new Dictionary<string, string> { ["brand"] = "#7a2e8c" })).Markup);
    }

    [Fact]
    public void Stylesheet_ships_tokens_dark_theme_and_logical_properties()
    {
        var css = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "../../../../src/wwwroot/canvas.css"));
        Assert.Contains("--brand:", css);
        Assert.Contains(":root[data-theme=\"dark\"]", css);
        Assert.DoesNotContain("margin-left", css);
        Assert.DoesNotContain("padding-right", css);
        Assert.DoesNotContain(".ex-", css);
    }
}
