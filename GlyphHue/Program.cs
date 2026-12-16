using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;

namespace GlyphHue;

static class Program
{
    public const string BackgroundArg = "--background";
    public const string GrantArg = "--grant-access";
    public static readonly uint ShowMessage = Native.RegisterWindowMessage("GlyphHue.Show");

    [STAThread]
    static int Main(string[] args)
    {
        if (args is [GrantArg, var sid])
            return GlyphColorizer.GrantAccess(sid) ? 0 : 1;

        using var mutex = new Mutex(true, "GlyphHue.SingleInstance", out var first);
        if (!first)
        {
            if (!args.Contains(BackgroundArg))
            {
                Native.AllowSetForegroundWindow(Native.ASFW_ANY);
                Native.PostMessage(Native.HWND_BROADCAST, ShowMessage, 0, 0);
            }
            return 0;
        }

        WinRT.ComWrappersSupport.InitializeComWrappers();
        Application.Start(_ =>
        {
            SynchronizationContext.SetSynchronizationContext(
                new DispatcherQueueSynchronizationContext(DispatcherQueue.GetForCurrentThread()));
            new App(showWindow: !args.Contains(BackgroundArg));
        });
        return 0;
    }
}
