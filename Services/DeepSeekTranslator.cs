using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace MouseTranslation.Services;

public sealed class DeepSeekTranslator : ITranslator
{
    private readonly HttpClient _http;
    private readonly ApiKeyStore _store;

    public DeepSeekTranslator(ApiKeyStore store)
    {
        _store = store;
        _http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
    }

    public async Task<string> TranslateAsync(string text, CancellationToken ct)
    {
        var settings = _store.Load();
        var apiKey = _store.GetApiKey();
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("未配置 API key");

        var payload = new
        {
            model = settings.Model,
            messages = new object[]
            {
                new
                {
                    role = "system",
                    content = "你是一个专业的英译中翻译助手。请把用户提供的英文文本翻译成简体中文，只输出译文本身，不要任何解释、注释、前后缀或引号；如果原文已是中文则原样返回。"
                },
                new { role = "user", content = text }
            },
            temperature = 0.3,
            stream = false
        };

        using var req = new HttpRequestMessage(
            HttpMethod.Post, settings.BaseUrl.TrimEnd('/') + "/chat/completions");
        req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + apiKey);
        req.Content = new StringContent(
            JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

        using var resp = await _http.SendAsync(req, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);

        if (!resp.IsSuccessStatusCode)
            throw new InvalidOperationException(FriendlyError((int)resp.StatusCode, body));

        try
        {
            using var doc = JsonDocument.Parse(body);
            var content = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            return (content ?? "").Trim();
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new InvalidOperationException("翻译结果解析失败：" + Truncate(body, 120));
        }
    }

    private static string FriendlyError(int status, string body)
    {
        return status switch
        {
            401 => "API key 无效，请在设置中检查",
            402 => "账户余额不足",
            429 => "请求过于频繁，请稍后再试",
            >= 500 => "翻译服务暂时不可用，请稍后再试",
            _ => $"翻译服务返回错误 ({status})：{Truncate(body, 120)}"
        };
    }

    private static string Truncate(string s, int max) => s.Length <= max ? s : s[..max];
}
