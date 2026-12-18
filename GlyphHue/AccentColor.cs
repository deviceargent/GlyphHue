using System.Globalization;

namespace GlyphHue;

/// <summary>Color math for a user-chosen accent color. No UI types, so the tests can compile it.</summary>
static class AccentColor
{
    /// <summary>Parses "#RRGGBB". Anything else is rejected and the caller falls back to Windows.</summary>
    public static bool TryParse(string? hex, out byte r, out byte g, out byte b)
    {
        r = g = b = 0;
        return hex is { Length: 7 } && hex[0] == '#'
            && byte.TryParse(hex.AsSpan(1, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out r)
            && byte.TryParse(hex.AsSpan(3, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out g)
            && byte.TryParse(hex.AsSpan(5, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out b);
    }

    public static string Hex(byte r, byte g, byte b) => $"#{r:X2}{g:X2}{b:X2}";

    /// <summary>
    /// Stand-in for Windows' AccentLight2, which the icons use in the dark theme and which Windows
    /// only gives for its own accent. Raises HSL lightness by 40% of the remaining room:
    /// #0078D4 becomes #4CB1FF (Windows uses #4CC2FF).
    /// </summary>
    public static string LightVariant(byte r, byte g, byte b)
    {
        var (h, s, l) = ToHsl(r, g, b);
        var (nr, ng, nb) = FromHsl(h, s, l + (1 - l) * 0.4);
        return Hex(nr, ng, nb);
    }

    static (double H, double S, double L) ToHsl(byte r, byte g, byte b)
    {
        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double max = Math.Max(rf, Math.Max(gf, bf)), min = Math.Min(rf, Math.Min(gf, bf));
        double l = (max + min) / 2, d = max - min;
        if (d == 0) return (0, 0, l);
        double s = d / (1 - Math.Abs(2 * l - 1));
        double h = max == rf ? (gf - bf) / d + (gf < bf ? 6 : 0)
                 : max == gf ? (bf - rf) / d + 2
                 : (rf - gf) / d + 4;
        return (h * 60, s, l);
    }

    static (byte R, byte G, byte B) FromHsl(double h, double s, double l)
    {
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs(h / 60 % 2 - 1));
        double m = l - c / 2;
        var (r, g, b) = (int)(h / 60) switch
        {
            0 => (c, x, 0.0),
            1 => (x, c, 0.0),
            2 => (0.0, c, x),
            3 => (0.0, x, c),
            4 => (x, 0.0, c),
            _ => (c, 0.0, x),
        };
        return ((byte)Math.Round((r + m) * 255), (byte)Math.Round((g + m) * 255), (byte)Math.Round((b + m) * 255));
    }
}
