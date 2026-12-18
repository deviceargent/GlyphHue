using Microsoft.Win32;

namespace GlyphHue;

static class Settings
{
    const string Key = @"HKEY_CURRENT_USER\Software\GlyphHue";
    const string RunPath = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public static bool Glyphs { get => Get("Glyphs", true); set => Set("Glyphs", value); }
    public static bool Classic { get => Get("Classic", true); set => Set("Classic", value); }
    public static bool ProgressBars { get => Get("ProgressBars", false); set => Set("ProgressBars", value); }

    /// <summary>Empty means: follow the Windows accent color. Otherwise "#RRGGBB".</summary>
    public static string CustomAccent
    {
        get => Registry.GetValue(Key, "CustomAccent", null) as string ?? "";
        set => Registry.SetValue(Key, "CustomAccent", value);
    }

    /// <summary>Empty means: follow Windows.</summary>
    public static string Language
    {
        get => Registry.GetValue(Key, "Language", null) as string ?? "";
        set => Registry.SetValue(Key, "Language", value);
    }

    public static bool Autostart
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunPath);
            return key?.GetValue("GlyphHue") is not null;
        }
        set
        {
            using var key = Registry.CurrentUser.CreateSubKey(RunPath);
            if (value) key.SetValue("GlyphHue", $"\"{Environment.ProcessPath}\" {Program.BackgroundArg}");
            else key.DeleteValue("GlyphHue", throwOnMissingValue: false);
        }
    }

    static bool Get(string name, bool fallback) => Registry.GetValue(Key, name, null) is int value ? value != 0 : fallback;
    static void Set(string name, bool value) => Registry.SetValue(Key, name, value ? 1 : 0);
}
