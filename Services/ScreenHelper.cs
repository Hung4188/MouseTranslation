using System.Runtime.InteropServices;

namespace MouseTranslation.Services;

public static class ScreenHelper
{
    private const int MONITOR_DEFAULTTONEAREST = 2;

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int x;
        public int y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int left;
        public int top;
        public int right;
        public int bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public int cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    public static (double X, double Y) ScreenPixelToDip(int x, int y)
    {
        var pt = new POINT { x = x, y = y };
        var hmon = MonitorFromPoint(pt, MONITOR_DEFAULTTONEAREST);
        GetDpi(hmon, out uint dpiX, out uint dpiY);
        return (x * 96.0 / dpiX, y * 96.0 / dpiY);
    }

    public static (double L, double T, double R, double B) GetMonitorWorkAreaDip(int x, int y)
    {
        var pt = new POINT { x = x, y = y };
        var hmon = MonitorFromPoint(pt, MONITOR_DEFAULTTONEAREST);
        var info = new MONITORINFO { cbSize = Marshal.SizeOf<MONITORINFO>() };
        GetMonitorInfo(hmon, ref info);
        GetDpi(hmon, out uint dpiX, out uint dpiY);
        double sx = 96.0 / dpiX, sy = 96.0 / dpiY;
        return (info.rcWork.left * sx, info.rcWork.top * sy,
                info.rcWork.right * sx, info.rcWork.bottom * sy);
    }

    private static void GetDpi(IntPtr hmon, out uint dpiX, out uint dpiY)
    {
        dpiX = 96;
        dpiY = 96;
        try
        {
            _ = GetDpiForMonitor(hmon, 0, out dpiX, out dpiY);
        }
        catch
        {
            // keep 96 defaults
        }
    }

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

    [DllImport("shcore.dll")]
    private static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);
}
