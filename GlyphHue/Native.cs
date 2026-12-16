using System.Runtime.InteropServices;

namespace GlyphHue;

static class Native
{
    public const uint WM_DPICHANGED = 0x02E0, WM_WTSSESSION_CHANGE = 0x02B1,
        WM_THEMECHANGED = 0x031A, WM_DWMCOLORIZATIONCOLORCHANGED = 0x0320;
    public const nint WTS_SESSION_UNLOCK = 8;
    public const nint HWND_BROADCAST = 0xFFFF;
    public const uint ASFW_ANY = 0xFFFFFFFF;

    public delegate nint SubclassProc(nint hwnd, uint msg, nint wParam, nint lParam, nuint id, nuint data);

    [DllImport("comctl32.dll")] public static extern bool SetWindowSubclass(nint hwnd, SubclassProc proc, nuint id, nuint data);
    [DllImport("comctl32.dll")] public static extern nint DefSubclassProc(nint hwnd, uint msg, nint wParam, nint lParam);
    [DllImport("wtsapi32.dll")] public static extern bool WTSRegisterSessionNotification(nint hwnd, int flags);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern uint RegisterWindowMessage(string name);
    [DllImport("user32.dll")] public static extern bool PostMessage(nint hwnd, uint msg, nint wParam, nint lParam);
    [DllImport("user32.dll")] public static extern bool AllowSetForegroundWindow(uint pid);
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(nint hwnd);
    [DllImport("user32.dll")] public static extern uint GetDpiForWindow(nint hwnd);

    [DllImport("user32.dll")] public static extern uint GetSysColor(int index);
    [DllImport("user32.dll")] public static extern bool SetSysColors(int count, int[] elements, uint[] colors);
    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)] public static extern nint OpenThemeData(nint hwnd, string classes);
    [DllImport("uxtheme.dll")] public static extern int CloseThemeData(nint theme);
    [DllImport("uxtheme.dll")] public static extern int GetThemeBitmap(nint theme, int part, int state, int prop, uint flags, out nint bitmap);
    [DllImport("gdi32.dll", EntryPoint = "GetObjectW")] public static extern int GetObject(nint handle, int size, out BITMAP bitmap);
    [DllImport("gdi32.dll")] public static extern int GetBitmapBits(nint bitmap, int size, byte[] bits);
    [DllImport("gdi32.dll")] public static extern int SetBitmapBits(nint bitmap, int size, byte[] bits);

    [StructLayout(LayoutKind.Sequential)]
    public struct BITMAP
    {
        public int Type, Width, Height, WidthBytes;
        public ushort Planes, BitsPixel;
        public nint Bits;
    }
}
