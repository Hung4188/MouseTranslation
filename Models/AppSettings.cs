namespace MouseTranslation.Models;

public sealed class AppSettings
{
    public string EncryptedApiKey { get; set; } = "";
    public string Model { get; set; } = "deepseek-chat";
    public string BaseUrl { get; set; } = "https://api.deepseek.com";
    public bool Enabled { get; set; } = true;
}
