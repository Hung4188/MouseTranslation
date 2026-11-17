using System.Collections.Specialized;
using System.Windows;
using System.Windows.Media.Imaging;
using WpfClipboard = System.Windows.Clipboard;
using WpfDataObject = System.Windows.DataObject;

namespace MouseTranslation.Services;

public sealed class ClipboardSnapshot
{
    public bool HasText { get; set; }
    public string? Text { get; set; }
    public StringCollection? Files { get; set; }
    public BitmapSource? Image { get; set; }
    public bool IsEmpty => !HasText && Files is null && Image is null;
}

public static class ClipboardHelper
{
    public static ClipboardSnapshot Capture()
    {
        var snap = new ClipboardSnapshot();
        Retry(() =>
        {
            snap.HasText = WpfClipboard.ContainsText(TextDataFormat.UnicodeText)
                           || WpfClipboard.ContainsText(TextDataFormat.Text);
            if (snap.HasText)
                snap.Text = WpfClipboard.GetText(TextDataFormat.UnicodeText);

            if (WpfClipboard.ContainsFileDropList())
                snap.Files = WpfClipboard.GetFileDropList();

            if (WpfClipboard.ContainsImage())
            {
                var img = WpfClipboard.GetImage();
                if (img is not null && img.CanFreeze) img.Freeze();
                snap.Image = img;
            }
        });
        return snap;
    }

    public static void Restore(ClipboardSnapshot snap)
    {
        if (snap.IsEmpty) return;
        Retry(() =>
        {
            var data = new WpfDataObject();
            if (snap.HasText && snap.Text is not null)
                data.SetText(snap.Text, TextDataFormat.UnicodeText);
            if (snap.Files is not null)
                data.SetFileDropList(snap.Files);
            if (snap.Image is not null)
                data.SetImage(snap.Image);
            WpfClipboard.SetDataObject(data, true);
        });
    }

    public static string? GetText()
    {
        string? result = null;
        Retry(() =>
        {
            if (WpfClipboard.ContainsText())
                result = WpfClipboard.GetText(TextDataFormat.UnicodeText);
        });
        return result;
    }

    private static void Retry(Action action, int attempts = 6)
    {
        for (int i = 0; i < attempts; i++)
        {
            try
            {
                action();
                return;
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                Thread.Sleep(10);
            }
            catch (Exception)
            {
                return;
            }
        }
    }
}
