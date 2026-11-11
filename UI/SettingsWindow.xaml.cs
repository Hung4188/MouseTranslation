using System.Net.Http;
using System.Windows;
using MouseTranslation.Services;

namespace MouseTranslation.UI;

public partial class SettingsWindow : Window
{
    private readonly ApiKeyStore _store;
    private bool _saved;

    public SettingsWindow(ApiKeyStore store)
    {
        _store = store;
        InitializeComponent();
        var existing = _store.GetApiKey();
        if (!string.IsNullOrEmpty(existing)) KeyBox.Password = existing;
    }

    public bool Saved => _saved;

    private void TestButton_Click(object sender, RoutedEventArgs e)
    {
        var key = KeyBox.Password.Trim();
        if (key.Length == 0)
        {
            StatusText.Text = "请先填写 API key。";
            return;
        }
        StatusText.Text = "正在测试…";
        _ = TestAsync(key);
    }

    private async Task TestAsync(string key)
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(12) };
            using var req = new HttpRequestMessage(HttpMethod.Get, "https://api.deepseek.com/models");
            req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + key);
            using var resp = await http.SendAsync(req);
            StatusText.Text = resp.IsSuccessStatusCode
                ? "✓ 连接成功，key 有效。"
                : $"连接失败 ({(int)resp.StatusCode})，请检查 key 是否正确。";
        }
        catch (Exception ex)
        {
            StatusText.Text = "连接失败：" + ex.Message;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        var key = KeyBox.Password.Trim();
        if (key.Length == 0)
        {
            StatusText.Text = "请先填写 API key。";
            return;
        }
        _store.SetApiKey(key);
        _saved = true;
        Close();
    }
}
