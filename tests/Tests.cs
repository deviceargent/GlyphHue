// Works on throwaway copies only. Run: dotnet run --project tests
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Principal;
using GlyphHue;

var root = Directory.CreateTempSubdirectory("glyphhue-test").FullName;
try
{
    var apps = Path.Combine(root, "SystemApps");
    string Theme(string t) => Path.Combine(apps, "MicrosoftWindows.Test", "FileExplorerExtensions", "Assets", "images", "contrast-standard", t);
    Directory.CreateDirectory(Theme("theme-light"));
    Directory.CreateDirectory(Theme("theme-dark"));
    var light = Path.Combine(Theme("theme-light"), "a.svg");
    var dark = Path.Combine(Theme("theme-dark"), "a.svg");
    const string lightSvg = "<svg><path fill=\"#0078D4\"/><path fill=\"#C239B3\"/><path fill=\"#0C59A4\"/></svg>";
    const string darkSvg = "<svg><path fill=\"#4CC2FF\"/></svg>";
    File.WriteAllText(light, lightSvg);
    var store = Path.Combine(root, "store.svg"); // stands in for the WinSxS copy
    File.WriteAllText(store, darkSvg);
    Check(CreateHardLink(dark, store, 0), "hard link created");

    var glyphs = new GlyphColorizer(apps, Path.Combine(root, "originals"));
    Check(glyphs.Apply("#C239B3", "#E183D9") is { Total: 2, Changed: 2, Failed: 0 }, "recolors both themes");
    Check(File.ReadAllText(dark).Contains("#E183D9"), "dark uses the light accent variant");
    Check(File.ReadAllText(store) == darkSvg, "hard-linked store copy is untouched");
    Check(glyphs.Apply("#C239B3", "#E183D9").Changed == 0, "second run changes nothing");

    glyphs.Apply("#CA5010", "#F7894A");
    Check(File.ReadAllText(light).Contains("#CA5010") && File.ReadAllText(light).Contains("#C239B3"), "an icon color equal to the old accent survives");

    const string updated = "<svg><path fill=\"#4CC2FF\" d=\"new\"/></svg>";
    File.WriteAllText(dark, updated); // Windows Update shipped a new icon
    glyphs.Apply("#C239B3", "#E183D9");
    Check(File.ReadAllText(dark) == updated.Replace("#4CC2FF", "#E183D9"), "updated icon is recolored");

    glyphs.Revert();
    Check(File.ReadAllText(light) == lightSvg && File.ReadAllText(dark) == updated, "revert restores the exact originals");

    // A user-chosen accent color, independent of the Windows accent.
    Check(AccentColor.TryParse("#C239B3", out var cr, out var cg, out var cb) && (cr, cg, cb) == (0xC2, 0x39, 0xB3), "custom hex parses");
    Check(!AccentColor.TryParse("C239B3", out _, out _, out _) && !AccentColor.TryParse("#C239B", out _, out _, out _) && !AccentColor.TryParse(null, out _, out _, out _), "invalid custom hex is rejected");
    Check(AccentColor.Hex(0xC2, 0x39, 0xB3) == "#C239B3", "hex formats uppercase");
    Check(AccentColor.LightVariant(0, 120, 212) == "#4CB1FF", "light variant approximates Windows AccentLight2");
    Check(AccentColor.LightVariant(90, 90, 90) == "#9C9C9C", "gray light variant stays gray");
    var customLight = AccentColor.LightVariant(0x12, 0x34, 0x56);
    Check(glyphs.Apply("#123456", customLight) is { Total: 2, Changed: 2, Failed: 0 } && File.ReadAllText(light).Contains("#123456") && File.ReadAllText(dark).Contains(customLight), "custom accent recolors both themes");
    glyphs.Revert();
    Check(File.ReadAllText(light) == lightSvg && File.ReadAllText(dark) == updated, "revert after custom accent restores the exact originals");

    using (File.Open(dark, FileMode.Open, FileAccess.Read, FileShare.Read))
        Check(glyphs.Apply("#C239B3", "#E183D9") is { Changed: 1, Failed: 1 }, "a blocked file is reported, the rest continue");
    Check(Directory.GetFiles(apps, "*.glyphhue", SearchOption.AllDirectories).Length == 0, "no temp files left");

    // The state GrantAccess leaves behind: the user may replace files in the folder, but not write to them.
    var sid = WindowsIdentity.GetCurrent().User!.Value;
    Icacls(dark, "/inheritance:r", "/grant:r", $"*{sid}:RX");
    Icacls(Theme("theme-dark"), "/inheritance:r", "/grant:r", $"*{sid}:(M,DC)");
    var writable = true;
    try { File.OpenWrite(dark).Dispose(); } catch (UnauthorizedAccessException) { writable = false; }
    Check(!writable && glyphs.Apply("#CA5010", "#F7894A").Failed == 0 && File.ReadAllText(dark).Contains("#F7894A"), "folder permission is enough to recolor a read-only icon");

    Check(ClassicColorizer.WithHue(0, 120, 212, ClassicColorizer.Hue(0, 120, 212)) == (0, 120, 212), "own hue keeps the color");
    Check(ClassicColorizer.WithHue(0, 0, 255, 0) == (255, 0, 0), "blue to red");
    Check(ClassicColorizer.WithHue(90, 90, 90, 300) == (90, 90, 90), "gray stays gray");

    string Auto(string windows) { CultureInfo.CurrentUICulture = new(windows); return Strings.Find("").Code; }
    Check(Auto("pl-PL") == "pl" && Auto("de-AT") == "de" && Auto("pt-BR") == "pt" && Auto("zh-CN") == "zh", "language follows Windows");
    Check(Auto("ja-JP") == "en", "unsupported Windows language falls back to English");
    Check(Strings.Find("fr").Code == "fr", "chosen language wins over Windows");
    Check(Strings.All.Length == 7 && Strings.All.All(s => s.Failed.Contains("{0}") && s.Failed.Contains("{1}")), "7 languages, counts present in each");
    Check(Strings.All.All(s => typeof(Strings).GetProperties().All(p => !string.IsNullOrWhiteSpace((string?)p.GetValue(s)))), "no empty texts");
    Console.WriteLine("OK");
}
finally { Directory.Delete(root, true); }

static void Icacls(params string[] args) => Process.Start(new ProcessStartInfo("icacls.exe", args) { RedirectStandardOutput = true })!.WaitForExit();

static void Check(bool ok, string what) => Console.WriteLine(ok ? $"pass: {what}" : throw new Exception($"FAIL: {what}"));

[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateHardLinkW")]
static extern bool CreateHardLink(string link, string existing, nint security);
