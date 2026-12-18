using System.ComponentModel;
using System.Diagnostics;
using System.Security.Principal;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using Windows.UI.ViewManagement;

namespace GlyphHue;

public sealed partial class MainWindow : Window
{
    readonly UISettings uiSettings = new();
    readonly GlyphColorizer glyphs = GlyphColorizer.ForSystem();
    readonly SemaphoreSlim gate = new(1);
    readonly DispatcherQueueTimer debounce;
    readonly Native.SubclassProc windowProc; // keeps the callback alive
    readonly nint hwnd;
    Color? lastAccent;
    bool lastCustom;
    bool loadingPicker, pickerOpen;
    Action showStatus = () => { };

    Strings T { get; set; } = Strings.Find(Settings.Language);

    public MainWindow()
    {
        InitializeComponent();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "GlyphHue.ico"));

        hwnd = WinRT.Interop.WindowNative.GetWindowHandle(this);
        var scale = Native.GetDpiForWindow(hwnd) / 96.0;
        AppWindow.Resize(new((int)(520 * scale), (int)(720 * scale)));
        AppWindow.Closing += (_, e) => { e.Cancel = true; AppWindow.Hide(); };

        // Windows sends several messages per change; apply once they settle.
        debounce = DispatcherQueue.CreateTimer();
        debounce.Interval = TimeSpan.FromMilliseconds(500);
        debounce.IsRepeating = false;
        debounce.Tick += async (_, _) => await ApplyAsync();

        windowProc = WindowProc;
        Native.SetWindowSubclass(hwnd, windowProc, 1, 0);
        Native.WTSRegisterSessionNotification(hwnd, 0);

        // Not translated, so it can be found from any language.
        LanguageBox.Items.Add("Auto (Windows)");
        foreach (var language in Strings.All) LanguageBox.Items.Add(language.Name);
        LanguageBox.SelectedIndex = 1 + Array.FindIndex(Strings.All, s => s.Code == Settings.Language);
        LanguageBox.SelectionChanged += (_, _) =>
        {
            Settings.Language = LanguageBox.SelectedIndex > 0 ? Strings.All[LanguageBox.SelectedIndex - 1].Code : "";
            T = Strings.Find(Settings.Language);
            Bindings.Update();
            UpdateAccentTitle();
            showStatus();
        };

        GlyphsToggle.IsOn = Settings.Glyphs;
        ClassicToggle.IsOn = Settings.Classic;
        ProgressToggle.IsOn = Settings.ProgressBars;
        ProgressToggle.IsEnabled = Settings.Classic;
        AutostartToggle.IsOn = Settings.Autostart;
        GlyphsToggle.Toggled += (_, _) => { Settings.Glyphs = GlyphsToggle.IsOn; Reapply(); };
        ClassicToggle.Toggled += (_, _) => { Settings.Classic = ProgressToggle.IsEnabled = ClassicToggle.IsOn; Reapply(); };
        ProgressToggle.Toggled += (_, _) => { Settings.ProgressBars = ProgressToggle.IsOn; Reapply(); };
        AutostartToggle.Toggled += (_, _) => Settings.Autostart = AutostartToggle.IsOn;

        Reapply();
    }

    nint WindowProc(nint window, uint msg, nint wParam, nint lParam, nuint id, nuint data)
    {
        if (msg == Program.ShowMessage)
        {
            AppWindow.Show();
            Activate();
            Native.SetForegroundWindow(hwnd);
        }
        else if (msg == Native.WM_DWMCOLORIZATIONCOLORCHANGED)
            debounce.Start();
        // Windows reloaded the theme, or may have: the in-memory colors are gone.
        else if (msg is Native.WM_THEMECHANGED or Native.WM_DPICHANGED
                 || msg == Native.WM_WTSSESSION_CHANGE && wParam == Native.WTS_SESSION_UNLOCK)
            Reapply();
        return Native.DefSubclassProc(window, msg, wParam, lParam);
    }

    void Reapply()
    {
        lastAccent = null;
        debounce.Start();
    }

    async Task ApplyAsync()
    {
        await gate.WaitAsync();
        try
        {
            var custom = AccentColor.TryParse(Settings.CustomAccent, out var r, out var g, out var b);
            var accent = custom ? Color.FromArgb(255, r, g, b) : uiSettings.GetColorValue(UIColorType.Accent);
            var light2 = custom ? AccentColor.LightVariant(r, g, b) : Hex(uiSettings.GetColorValue(UIColorType.AccentLight2));
            if (accent == lastAccent && custom == lastCustom) return;
            lastAccent = accent;
            lastCustom = custom;

            Swatch.Background = new SolidColorBrush(accent);
            AccentTitle.Text = custom ? T.CustomAccent : T.Accent;
            AccentText.Text = Hex(accent);

            bool useGlyphs = Settings.Glyphs, classic = Settings.Classic, progress = Settings.ProgressBars;
            var result = await Task.Run(() =>
            {
                if (classic) ClassicColorizer.Apply(accent.R, accent.G, accent.B, progress);
                return useGlyphs ? glyphs.Apply(Hex(accent), light2) : glyphs.Revert();
            });
            showStatus = () => ShowResult(result, useGlyphs);
        }
        catch (Exception e)
        {
            lastAccent = null;
            showStatus = () => SetStatus(InfoBarSeverity.Error, T.Error, e.Message);
        }
        finally { gate.Release(); }
        showStatus();
    }

    void ShowResult(GlyphColorizer.Result result, bool colored)
    {
        if (result.Total == 0)
            SetStatus(InfoBarSeverity.Warning, T.NotFound, T.NotFoundHint);
        else if (result.Failed > 0)
            SetStatus(InfoBarSeverity.Warning, string.Format(T.Failed, result.Failed, result.Total), T.FailedHint, grant: true);
        else
            SetStatus(InfoBarSeverity.Success, colored ? T.Current : T.Original, T.ReopenHint);
    }

    void SetStatus(InfoBarSeverity severity, string title, string message, bool grant = false)
    {
        Status.Severity = severity;
        Status.Title = title;
        Status.Message = message;
        GrantButton.Visibility = grant ? Visibility.Visible : Visibility.Collapsed;
    }

    void UpdateAccentTitle() =>
        AccentTitle.Text = AccentColor.TryParse(Settings.CustomAccent, out _, out _, out _) ? T.CustomAccent : T.Accent;

    void OnColorFlyoutOpening(object sender, object e)
    {
        loadingPicker = true;
        AccentPicker.Color = AccentColor.TryParse(Settings.CustomAccent, out var r, out var g, out var b)
            ? Color.FromArgb(255, r, g, b)
            : uiSettings.GetColorValue(UIColorType.Accent);
        // The picker may raise ColorChanged while or just after its color is set; ignore those.
        DispatcherQueue.TryEnqueue(() =>
        {
            loadingPicker = false;
            pickerOpen = true;
        });
    }

    void OnColorFlyoutClosed(object sender, object e) => pickerOpen = false;

    void OnPickerColorChanged(ColorPicker sender, ColorChangedEventArgs args)
    {
        // The picker also raises ColorChanged when it first loads, before anyone picks a color.
        if (loadingPicker || !pickerOpen) return;
        Settings.CustomAccent = Hex(args.NewColor);
        Reapply();
    }

    void OnFollowWindows(object sender, RoutedEventArgs e)
    {
        Settings.CustomAccent = "";
        ColorFlyout.Hide();
        Reapply();
    }

    void OnApply(object sender, RoutedEventArgs e) => Reapply();

    void OnQuit(object sender, RoutedEventArgs e) => Application.Current.Exit();

    async void OnGrant(object sender, RoutedEventArgs e)
    {
        try
        {
            using var identity = WindowsIdentity.GetCurrent();
            using var process = Process.Start(new ProcessStartInfo(Environment.ProcessPath!)
            {
                UseShellExecute = true,
                Verb = "runas",
                Arguments = $"{Program.GrantArg} {identity.User!.Value}",
            })!;
            await process.WaitForExitAsync();
            Reapply();
        }
        catch (Win32Exception) { } // the user declined the UAC prompt
    }

    static string Hex(Color c) => $"#{c.R:X2}{c.G:X2}{c.B:X2}";
}
