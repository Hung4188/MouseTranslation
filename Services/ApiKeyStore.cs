using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MouseTranslation.Models;

namespace MouseTranslation.Services;

public sealed class ApiKeyStore
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("MouseTranslation.v1");
    private readonly string _configDir;
    private readonly string _configPath;

    public ApiKeyStore()
    {
        _configDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MouseTranslation");
        _configPath = Path.Combine(_configDir, "config.json");
    }

    public AppSettings Load()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(_configPath));
                if (settings is not null) return settings;
            }
        }
        catch
        {
            // fall through to defaults
        }
        return new AppSettings();
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(_configDir);
        var json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(_configPath, json);
    }

    public void SetApiKey(string apiKey)
    {
        var settings = Load();
        settings.EncryptedApiKey = Protect(apiKey);
        Save(settings);
    }

    public string GetApiKey()
    {
        var settings = Load();
        if (string.IsNullOrEmpty(settings.EncryptedApiKey)) return "";
        try
        {
            return Unprotect(settings.EncryptedApiKey);
        }
        catch
        {
            return "";
        }
    }

    private static string Protect(string plain)
    {
        var bytes = ProtectedData.Protect(
            Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(bytes);
    }

    private static string Unprotect(string encoded)
    {
        var bytes = ProtectedData.Unprotect(
            Convert.FromBase64String(encoded), Entropy, DataProtectionScope.CurrentUser);
        return Encoding.UTF8.GetString(bytes);
    }
}
