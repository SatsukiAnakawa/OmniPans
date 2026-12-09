namespace OmniPans.Infrastructure.Application;

// Windowsスタートアップ（レジストリ）登録管理サービス
[SupportedOSPlatform("windows")]
public class StartupService(ILogger<StartupService> logger)
{
    private const string RunKeyPath = @"SOFTWARE\Microsoft\Windows\CurrentVersion\Run";

    public bool IsEnabled()
    {
        using var runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: false);
        return runKey?.GetValue(AppConstants.AppName) is not null;
    }

    public void SetEnabled(bool isEnabled)
    {
        using var runKey = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true);
        if (runKey is null)
        {
            logger.LogError("レジストリキーを開けませんでした。スタートアップ設定を変更できません。");
            return;
        }

        try
        {
            if (!isEnabled)
            {
                runKey.DeleteValue(AppConstants.AppName, false);
                logger.LogInformation("スタートアップから登録解除しました。");
                return;
            }

            string? exePath = Environment.ProcessPath;
            if (string.IsNullOrEmpty(exePath))
            {
                logger.LogError("実行ファイルのパスを取得できませんでした。");
                return;
            }

            runKey.SetValue(AppConstants.AppName, $"\"{exePath}\"");
            logger.LogInformation("スタートアップに登録しました。");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "スタートアップ設定の変更中にエラーが発生しました。");
        }
    }
}
