using System.Runtime.InteropServices;
using System.Windows;
using MouseTranslation.UI;

namespace MouseTranslation.Services;

public sealed class SelectionWatcher : IDisposable
{
    private readonly GlobalMouseHook _hook = new();
    private readonly ITranslator _translator;
    private readonly ApiKeyStore _store;
    private readonly Func<TranslationPopup> _popupFactory;

    private TranslationPopup? _openPopup;
    private CancellationTokenSource? _cts;
    private bool _enabled = true;

    public event Action? SettingsNeeded;

    public SelectionWatcher(ITranslator translator, ApiKeyStore store, Func<TranslationPopup> popupFactory)
    {
        _translator = translator;
        _store = store;
        _popupFactory = popupFactory;
        _hook.DragCompleted += OnDragCompleted;
        _hook.LeftButtonDown += OnLeftButtonDown;
    }

    public bool Enabled
    {
        get => _enabled;
        set => _enabled = value;
    }

    public void Start() => _hook.Start();
    public void Stop() => _hook.Stop();

    private void OnLeftButtonDown(ScreenPoint point)
    {
        if (_openPopup is null) return;
        if (!_openPopup.ContainsScreenPoint(point))
            ClosePopup();
    }

    private void ClosePopup()
    {
        var p = _openPopup;
        _openPopup = null;
        p?.Dispatcher.Invoke(() => p.Close());
    }

    private void OnDragCompleted(ScreenPoint point)
    {
        if (!_enabled) return;
        if (_openPopup is not null) return;
        _ = Task.Run(() => HandleSelectionAsync(point));
    }

    private async Task HandleSelectionAsync(ScreenPoint point)
    {
        string? text;
        try
        {
            text = await CaptureSelectionAsync();
        }
        catch
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(text) || !LooksLikeEnglish(text)) return;

        var popup = await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var p = _popupFactory();
            p.Closed += (_, _) => _openPopup = null;
            p.ShowNear(point);
            _openPopup = p;
            return p;
        });

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var result = await _translator.TranslateAsync(text, token);
            if (!popup.IsVisible) return;
            await popup.Dispatcher.InvokeAsync(() => popup.SetResult(result));
        }
        catch (OperationCanceledException)
        {
            // replaced by a newer request
        }
        catch (Exception ex)
        {
            if (!popup.IsVisible) return;
            bool keyMissing = ex is InvalidOperationException && ex.Message.Contains("未配置");
            var msg = keyMissing
                ? "尚未配置 API key，请右键托盘图标 → 设置。"
                : "翻译失败：" + ex.Message;
            await popup.Dispatcher.InvokeAsync(() =>
            {
                popup.SetError(msg);
                if (keyMissing) SettingsNeeded?.Invoke();
            });
        }
    }

    private async Task<string?> CaptureSelectionAsync()
    {
        var dispatcher = System.Windows.Application.Current.Dispatcher;

        // 1) 保存旧剪贴板（UI 线程，快速）
        var snap = await dispatcher.InvokeAsync(() => ClipboardHelper.Capture());

        try
        {
            // 2) 记录序列号并发送 Ctrl+C（线程安全，无需 UI 线程）
            var seqBefore = GetClipboardSequenceNumber();
            SendCtrlC();

            // 3) 后台轮询序列号，绝不阻塞 UI 线程，
            //    避免低层鼠标钩子因线程阻塞超时被系统摘除、以及由此导致的输入卡顿。
            bool changed = false;
            for (int i = 0; i < 10; i++)
            {
                await Task.Delay(50);
                if (GetClipboardSequenceNumber() != seqBefore)
                {
                    changed = true;
                    break;
                }
            }
            if (!changed) return null; // 剪贴板没变 → 复制失败，跳过（不误用旧内容）

            // 4) 读取文本（UI 线程，快速）
            for (int j = 0; j < 4; j++)
            {
                var t = await dispatcher.InvokeAsync(() => ClipboardHelper.GetText());
                if (!string.IsNullOrEmpty(t)) return t;
                await Task.Delay(30);
            }
            return null; // 变化了但非文本（如复制了文件/图片）
        }
        finally
        {
            // 5) 恢复剪贴板（UI 线程，快速）
            await dispatcher.InvokeAsync(() => ClipboardHelper.Restore(snap));
        }
    }

    private static bool LooksLikeEnglish(string s)
    {
        s = s.Trim();
        if (s.Length == 0 || s.Length > 5000) return false;
        int asciiLetters = 0, cjk = 0;
        foreach (var ch in s)
        {
            if ((ch >= 'A' && ch <= 'Z') || (ch >= 'a' && ch <= 'z')) asciiLetters++;
            else if (ch >= 0x4E00 && ch <= 0x9FFF) cjk++;
        }
        return asciiLetters > 0 && cjk <= asciiLetters;
    }

    private static void SendCtrlC()
    {
        var inputs = new[]
        {
            Key(VK_CONTROL, false),
            Key(VK_C, false),
            Key(VK_C, true),
            Key(VK_CONTROL, true)
        };
        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    private static INPUT Key(ushort vk, bool up) => new()
    {
        type = INPUT_KEYBOARD,
        U = new InputUnion
        {
            ki = new KEYBDINPUT
            {
                wVk = vk,
                wScan = 0,
                dwFlags = up ? KEYEVENTF_KEYUP : 0u,
                time = 0,
                dwExtraInfo = IntPtr.Zero
            }
        }
    };

    public void Dispose()
    {
        _hook.DragCompleted -= OnDragCompleted;
        _hook.LeftButtonDown -= OnLeftButtonDown;
        _cts?.Cancel();
        _cts?.Dispose();
        _hook.Dispose();
    }

    private const uint INPUT_KEYBOARD = 1;
    private const ushort VK_CONTROL = 0x11;
    private const ushort VK_C = 0x43;
    private const uint KEYEVENTF_KEYUP = 0x0002;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)] public MOUSEINPUT mi;
        [FieldOffset(0)] public KEYBDINPUT ki;
        [FieldOffset(0)] public HARDWAREINPUT hi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct KEYBDINPUT
    {
        public ushort wVk;
        public ushort wScan;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct HARDWAREINPUT
    {
        public uint uMsg;
        public ushort wParamL;
        public ushort wParamH;
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    [DllImport("user32.dll")]
    private static extern uint GetClipboardSequenceNumber();
}
