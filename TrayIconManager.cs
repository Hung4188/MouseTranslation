using System.Drawing;
using System.Windows.Forms;
using MouseTranslation.Services;
using MouseTranslation.UI;

namespace MouseTranslation;

public sealed class TrayIconManager : IDisposable
{
    private readonly NotifyIcon _notify;
    private readonly ApiKeyStore _store = new();
    private readonly SelectionWatcher _watcher;
    private bool _enabled = true;

    public TrayIconManager()
    {
        _notify = new NotifyIcon();
        var translator = new DeepSeekTranslator(_store);
        _watcher = new SelectionWatcher(translator, _store, () => new TranslationPopup());
        _watcher.SettingsNeeded += OpenSettings;
    }

    public void Initialize()
    {
        _notify.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Environment.ProcessPath!)
                       ?? SystemIcons.Application;
        _notify.Text = "MouseTranslation 划词翻译";
        _notify.Visible = true;

        var menu = new ContextMenuStrip();
        menu.Items.Add("启用/暂停", null, (_, _) => ToggleEnabled());
        menu.Items.Add("设置…", null, (_, _) => OpenSettings());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("退出", null, (_, _) => ExitApp());
        _notify.ContextMenuStrip = menu;
        _notify.DoubleClick += (_, _) => OpenSettings();

        _watcher.Start();

        if (string.IsNullOrEmpty(_store.GetApiKey()))
            OpenSettings();
    }

    private void ToggleEnabled()
    {
        _enabled = !_enabled;
        _watcher.Enabled = _enabled;
        _notify.Text = _enabled
            ? "MouseTranslation 划词翻译"
            : "MouseTranslation 划词翻译（已暂停）";
    }

    private void OpenSettings()
    {
        var existing = System.Windows.Application.Current.Windows
            .OfType<SettingsWindow>()
            .FirstOrDefault();
        if (existing is not null)
        {
            existing.Activate();
            return;
        }
        var win = new SettingsWindow(_store);
        win.Show();
    }

    private void ExitApp()
    {
        _notify.Visible = false;
        System.Windows.Application.Current.Shutdown();
    }

    public void Dispose()
    {
        _watcher.Dispose();
        _notify.Dispose();
    }
}
