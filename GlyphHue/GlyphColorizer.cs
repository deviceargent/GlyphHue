using System.Diagnostics;
using System.Globalization;
using System.Security.AccessControl;
using System.Security.Principal;

namespace GlyphHue;

/// <summary>Recolors the File Explorer SVG icons.</summary>
/// <remarks>
/// The idea comes from https://github.com/krlvm/AccentColorizer-E11 by krlvm; this is an independent implementation.
/// The untouched icon is kept in originalsRoot and every recolor starts from it, so colors never
/// drift and an icon replaced by Windows Update is picked up as a new original.
/// shortcut: originals are per user, move them to ProgramData if several users run this on one PC.
/// </remarks>
class GlyphColorizer(string systemApps, string originalsRoot)
{
    const string LightAccent = "#0078D4", DarkAccent = "#4CC2FF", Spotlight = "#0C59A4";

    public record Result(int Total, int Changed, int Failed);

    public static GlyphColorizer ForSystem() => new(
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "SystemApps"),
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "GlyphHue", "originals"));

    public Result Apply(string accent, string accentLight2) => Run(accent, accentLight2, Blend("#251840", accent, 82));

    public Result Revert() => Run(LightAccent, DarkAccent, Spotlight);

    Result Run(string accent, string accentLight2, string spotlight)
    {
        Dictionary<string, string> light = new() { [LightAccent] = accent, [Spotlight] = spotlight };
        Dictionary<string, string> dark = new() { [DarkAccent] = accentLight2 };
        int total = 0, changed = 0, failed = 0;
        foreach (var dir in FindThemeDirs())
        {
            var colors = dir.EndsWith("theme-light") ? light : dark;
            foreach (var file in Directory.GetFiles(dir, "*.svg"))
            {
                total++;
                try { if (Recolor(file, colors)) changed++; }
                catch (Exception e) when (e is UnauthorizedAccessException or IOException) { failed++; }
            }
        }
        return new(total, changed, failed);
    }

    // The package holding the icons has moved between Windows releases, so look in all of them.
    IEnumerable<string> FindThemeDirs() =>
        from root in new[] { systemApps, Path.Combine(systemApps, "SxS") }
        where Directory.Exists(root)
        from package in Directory.GetDirectories(root, "MicrosoftWindows.*")
        from theme in new[] { "theme-light", "theme-dark" }
        let dir = Path.Combine(package, "FileExplorerExtensions", "Assets", "images", "contrast-standard", theme)
        where Directory.Exists(dir)
        select dir;

    bool Recolor(string file, Dictionary<string, string> colors)
    {
        var current = File.ReadAllText(file);
        var backup = Path.Combine(originalsRoot, Path.GetRelativePath(systemApps, file));
        var original = File.Exists(backup) ? File.ReadAllText(backup) : null;

        if (original is null || !SameExceptColors(original, current, colors.Keys))
        {
            original = current;
            Directory.CreateDirectory(Path.GetDirectoryName(backup)!);
            File.WriteAllText(backup, original);
        }

        var target = original;
        foreach (var (from, to) in colors) target = target.Replace(from, to);
        if (target == current) return false;
        Replace(file, target);
        return true;
    }

    /// <summary>True when the texts differ only where the original has one of the accent colors.</summary>
    static bool SameExceptColors(string original, string current, IEnumerable<string> colors)
    {
        if (original.Length != current.Length) return false;
        var masked = current.ToCharArray();
        foreach (var color in colors)
            for (var i = original.IndexOf(color); i >= 0; i = original.IndexOf(color, i + color.Length))
                color.CopyTo(0, masked, i, color.Length);
        return original.AsSpan().SequenceEqual(masked);
    }

    // Swap in a new file instead of writing in place: these icons can be hard links into WinSxS,
    // and writing through the link corrupts the copy Windows uses for repairs.
    static void Replace(string file, string text)
    {
        var temp = file + ".glyphhue";
        try
        {
            File.WriteAllText(temp, text);
            var acl = new FileSecurity();
            acl.SetSecurityDescriptorSddlForm(
                new FileInfo(file).GetAccessControl(AccessControlSections.Access).GetSecurityDescriptorSddlForm(AccessControlSections.Access),
                AccessControlSections.Access);
            new FileInfo(temp).SetAccessControl(acl);
            File.Move(temp, file, overwrite: true);
        }
        catch
        {
            File.Delete(temp);
            throw;
        }
    }

    static string Blend(string a, string b, int weight)
    {
        int Channel(string c, int i) => int.Parse(c.AsSpan(1 + 2 * i, 2), NumberStyles.HexNumber);
        int Mix(int i) => (int)Math.Round((Channel(a, i) * weight + Channel(b, i) * (255 - weight)) / 255.0);
        return $"#{Mix(0):X2}{Mix(1):X2}{Mix(2):X2}";
    }

    /// <summary>Runs elevated. Lets one user replace files in the icon folders; the files keep their own permissions.</summary>
    public static bool GrantAccess(string userSid)
    {
        var sid = new SecurityIdentifier(userSid).Value;
        return ForSystem().FindThemeDirs().ToList().TrueForAll(dir =>
            Exec("takeown.exe", "/A", "/F", dir) && Exec("icacls.exe", dir, "/grant", $"*{sid}:(M,DC)"));
    }

    static bool Exec(string exe, params string[] args)
    {
        using var process = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, exe), args) { CreateNoWindow = true })!;
        process.WaitForExit();
        return process.ExitCode == 0;
    }
}
