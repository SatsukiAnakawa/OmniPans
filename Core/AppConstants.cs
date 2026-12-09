namespace OmniPans.Core;

// アプリケーション全体で共有する定数定義
public static class AppConstants
{
    // 全般
    public const string AppName = "OmniPans";
    public const string MutexName = "OmniPans-SatsukiAnakawa-Mutex";
#pragma warning disable S1075
    public const string AppIconUri = "pack://application:,,,/Application/app_icon.ico";
#pragma warning restore S1075

    // ログ関連
    public const string MainLoggerName = "App";
    public const string LogFilePath = "logs/omnipans_log_.txt";

    // 設定関連
    public const string UserSettingsFileName = "omnipans_user_device_preferences.json";
    public const string LanguageSettingsFileName = "omnipans_language.txt";
    public static string AppDataDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        AppName);

    // UI関連
    public const string TrayContextMenuResourceKey = "TrayContextMenu";
    public const double VolumeThresholdLow = 33;
    public const double VolumeThresholdMid = 67;
}
