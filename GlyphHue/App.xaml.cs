using Microsoft.UI.Xaml;

namespace GlyphHue;

public partial class App : Application
{
    readonly bool showWindow;
    MainWindow? window;

    public App(bool showWindow)
    {
        this.showWindow = showWindow;
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        // The window exists even in the background: it receives the theme broadcasts.
        window = new MainWindow();
        if (showWindow) window.Activate();
    }
}
