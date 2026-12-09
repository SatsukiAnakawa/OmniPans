namespace OmniPans.Infrastructure.UserSettings;

// デバイス設定のJSONファイル読み書きサービス
public class DeviceSettingsManager(
    ILogger<DeviceSettingsManager> logger,
    string settingsFilePath)
{
    private static readonly JsonSerializerOptions SerializerOptions = new() { WriteIndented = true };

    // 設定ファイルから全デバイス設定を読み込み
    public Dictionary<string, DeviceSettings> LoadSettings()
    {
        if (!File.Exists(settingsFilePath))
        {
            logger.LogWarning("設定ファイルが見つかりません: {FilePath}。空の設定を返します。", settingsFilePath);
            return [];
        }

        try
        {
            string jsonString = File.ReadAllText(settingsFilePath);
            var settings = JsonSerializer.Deserialize<Dictionary<string, DeviceSettings>>(jsonString);
            return settings ?? [];
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "設定ファイル {FilePath} の読み込みまたは解析中にエラー発生。", settingsFilePath);
            return [];
        }
    }

    // 全デバイス設定をJSONファイルへ非同期保存
    public async Task SaveSettingsAsync(Dictionary<string, DeviceSettings>? settings)
    {
        if (settings is null) return;
        try
        {
            string? directoryName = Path.GetDirectoryName(settingsFilePath);
            if (!string.IsNullOrEmpty(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }

            string jsonString = JsonSerializer.Serialize(settings, SerializerOptions);
            await File.WriteAllTextAsync(settingsFilePath, jsonString);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "設定ファイル {FilePath} への保存中にエラー発生。", settingsFilePath);
        }
    }
}
