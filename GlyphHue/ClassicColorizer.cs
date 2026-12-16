using System.Runtime.InteropServices;

namespace GlyphHue;

/// <summary>
/// Recolors classic controls by changing the hue of the loaded visual style bitmaps and system colors.
/// Ported from https://github.com/krlvm/AccentColorizer, Copyright (c) 2021-2022 krlvm, MIT License.
/// Everything stays in memory: Windows restores it at sign-in or when the theme is reloaded.
/// </summary>
static class ClassicColorizer
{
    const int Dib = 2; // TMT_DIBDATA
    const uint GBF_DIRECT = 1;

    readonly record struct Rule(string Class, int Part, int PartEnd, int State, int StateEnd, int Prop = Dib, int PropEnd = Dib);

    static readonly Rule[] Rules =
    [
        new("BUTTON", 1, 1, 0, 0), new("BUTTON", 2, 3, 0, 0, 1, 7), new("BUTTON", 4, 4, 0, 0, 1, 3),
        new("COMBOBOX", 1, 7, 0, 0), new("EDIT", 6, 9, 0, 0), new("TAB", 1, 8, 0, 1),
        new("TRACKBAR", 3, 8, 0, 0, 1, 7), new("LISTBOX", 1, 5, 0, 0), new("SPIN", 1, 4, 0, 0),
        new("HEADERSTYLE", 1, 1, 0, 0), new("Header", 1, 1, 0, 0),

        new("Toolbar", 1, 4, 1, 1), new("ExplorerMenu::Toolbar", 1, 4, 1, 1), new("Alternate::Toolbar", 1, 4, 1, 1),
        new("Communications::Toolbar", 1, 4, 1, 1), new("InfoPaneToolbar::Toolbar", 1, 4, 1, 1),
        new("BB::Toolbar", 1, 4, 0, 0), new("Go::Toolbar", 1, 1, 1, 1), new("InactiveGo::Toolbar", 1, 1, 1, 1),
        new("MaxGo::Toolbar", 1, 1, 1, 1), new("LVPopup::Toolbar", 1, 1, 1, 1), new("LVPopupBottom::Toolbar", 1, 1, 1, 1),
        new("InactiveBB::Toolbar", 3, 3, 1, 1), new("InactiveBB::Toolbar", 4, 4, 1, 6, 1, 6),
        new("InactiveBBComposited::Toolbar", 4, 4, 1, 6, 1, 6), new("SearchButton::Toolbar", 3, 4, 1, 7, 1, 7),
        new("StartMenu::Toolbar", 10, 10, 1, 1), new("StartMenu::Toolbar", 12, 12, 1, 1),

        new("BreadcrumbBar", 1, 1, 0, 0), new("PreviewPane", 1, 1, 1, 1),
        new("CommandModule", 1, 7, 0, 1), new("CommandModule", 9, 11, 0, 1),
        new("Explorer::TreeView", 1, 6, 1, 2), new("Explorer::TreeView", 4, 4, 1, 7, 1, 7), new("TreeView", 0, 10, 0, 10, 0, 10),
        new("Explorer::ListView", 1, 10, 1, 16), new("Explorer::ListView", 8, 9, 1, 7, 1, 7),
        new("ListView", 8, 9, 1, 7, 1, 7), new("Desktop::ListView", 1, 1, 0, 9),
        new("ItemsView", 3, 3, 1, 7), new("ItemsView::Header", 1, 1, 0, 0), new("ItemsView::Header", 1, 16, 1, 16),
        new("ItemsView::ListView", 1, 16, 1, 16), new("ItemsView::ListView", 8, 9, 1, 7, 1, 7),
        new("Navigation", 0, 10, 0, 10, 0, 10), new("DragDrop", 7, 8, 0, 0), new("PAUSE", 1, 1, 0, 0, 1, 7),
        new("MONTHCAL", 1, 4, 0, 1), new("MONTHCAL", 5, 5, 1, 6), new("DatePicker", 1, 2, 0, 1, 1, 2),

        new("Rebar", 6, 6, 0, 0), new("Rebar", 4, 6, 1, 1), new("Navbar::Rebar", 6, 6, 0, 1),
        new("InactiveNavbar::Rebar", 6, 6, 0, 1), new("Communications::Rebar", 6, 6, 0, 0),
        new("CopyClose", 1, 1, 1, 7, 1, 7), new("SearchBox", 2, 2, 1, 7, 1, 7), new("SearchBoxComposited::SearchBox", 2, 2, 1, 7, 1, 7),
        new("TaskbandExtendedUI", 6, 9, 0, 1),
        new("Menu", 7, 8, 0, 0), new("Menu", 12, 14, 0, 0), new("Menu", 11, 11, 0, 7, 0, 7),
        new("StartPanel", 1, 1, 1, 1), new("StartPanelPriv", 1, 38, 0, 0), new("StartPanelComposited::StartPanelPriv", 1, 38, 0, 0),
    ];

    static readonly Rule[] ProgressRules =
    [
        new("Progress", 5, 5, 4, 4), new("Progress", 3, 10, 1, 1),
        new("Indeterminate::Progress", 3, 10, 1, 1), new("AB::AddressBand", 1, 1, 1, 1),
    ];

    // ACTIVECAPTION, GRADIENTACTIVECAPTION, HIGHLIGHT, HOTLIGHT, MENUHILIGHT
    static readonly int[] SysElements = [2, 27, 13, 26, 29];

    public static void Apply(byte r, byte g, byte b, bool progressBars)
    {
        // A gray accent has no hue; the formula would turn everything red.
        if (r == g && g == b) return;
        var hue = Hue(r, g, b);

        Native.SetSysColors(SysElements.Length, SysElements, Array.ConvertAll(SysElements, element =>
        {
            var c = Native.GetSysColor(element);
            var (nr, ng, nb) = WithHue((byte)c, (byte)(c >> 8), (byte)(c >> 16), hue);
            return (uint)(nr | ng << 8 | nb << 16);
        }));

        foreach (var rule in progressBars ? Rules.Concat(ProgressRules) : Rules) Apply(rule, hue);
    }

    static void Apply(Rule rule, double hue)
    {
        var theme = Native.OpenThemeData(0, rule.Class);
        if (theme == 0) return;
        for (var part = rule.Part; part <= rule.PartEnd; part++)
            for (var state = rule.State; state <= rule.StateEnd; state++)
                for (var prop = rule.Prop; prop <= rule.PropEnd; prop++)
                    if (Native.GetThemeBitmap(theme, part, state, prop, GBF_DIRECT, out var bitmap) == 0 && bitmap != 0)
                        Recolor(bitmap, hue);
        Native.CloseThemeData(theme);
    }

    static void Recolor(nint handle, double hue)
    {
        if (Native.GetObject(handle, Marshal.SizeOf<Native.BITMAP>(), out var bm) == 0 || bm.BitsPixel != 32) return;
        var bits = new byte[bm.Width * bm.Height * 4];
        if (Native.GetBitmapBits(handle, bits.Length, bits) != bits.Length) return;
        for (var i = 0; i < bits.Length; i += 4)
            (bits[i + 2], bits[i + 1], bits[i]) = WithHue(bits[i + 2], bits[i + 1], bits[i], hue);
        Native.SetBitmapBits(handle, bits.Length, bits);
    }

    public static double Hue(byte r, byte g, byte b)
    {
        double max = Math.Max(r, Math.Max(g, b)), delta = max - Math.Min(r, Math.Min(g, b));
        if (delta == 0) return 0;
        var h = r == max ? (g - b) / delta : g == max ? 2 + (b - r) / delta : 4 + (r - g) / delta;
        return (h * 60 + 360) % 360;
    }

    /// <summary>Same saturation and value, different hue. Max and min stay exact, so repeated calls never darken the color.</summary>
    public static (byte R, byte G, byte B) WithHue(byte r, byte g, byte b, double hue)
    {
        byte max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
        if (max == min) return (r, g, b);
        var sector = hue / 60;
        var mid = (byte)Math.Round(min + (max - min) * (1 - Math.Abs(sector % 2 - 1)));
        return (int)sector switch
        {
            0 => (max, mid, min),
            1 => (mid, max, min),
            2 => (min, max, mid),
            3 => (min, mid, max),
            4 => (mid, min, max),
            _ => (max, min, mid),
        };
    }
}
