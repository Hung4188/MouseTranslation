using System.Windows;
using MouseTranslation.Services;

namespace MouseTranslation.UI;

public partial class TranslationPopup : Window
{
    public TranslationPopup()
    {
        InitializeComponent();
    }

    public void ShowNear(ScreenPoint point)
    {
        var (x, y) = ScreenHelper.ScreenPixelToDip(point.X + 8, point.Y + 16);
        Left = x;
        Top = y;
        Show();
        ClampToWorkArea(point);
    }

    public void SetResult(string text) => ContentText.Text = text;

    public void SetError(string message)
    {
        ContentText.Text = message;
        ContentText.Foreground = System.Windows.Media.Brushes.Crimson;
    }

    public bool ContainsScreenPoint(ScreenPoint p)
    {
        if (!IsLoaded) return false;
        var (x, y) = ScreenHelper.ScreenPixelToDip(p.X, p.Y);
        return x >= Left && x <= Left + ActualWidth && y >= Top && y <= Top + ActualHeight;
    }

    private void ClampToWorkArea(ScreenPoint point)
    {
        var (l, t, r, b) = ScreenHelper.GetMonitorWorkAreaDip(point.X, point.Y);
        var w = ActualWidth;
        var h = ActualHeight;
        var x = Left;
        var y = Top;
        if (x + w > r) x = r - w - 4;
        if (y + h > b) y = b - h - 4;
        if (x < l) x = l + 4;
        if (y < t) y = t + 4;
        Left = x;
        Top = y;
    }
}
