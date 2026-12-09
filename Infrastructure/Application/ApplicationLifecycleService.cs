namespace OmniPans.Infrastructure.Application;

// アプリケーションの終了処理とライフサイクル管理サービス
public class ApplicationLifecycleService(
    ILogger<ApplicationLifecycleService> logger,
    UserDevicePreferencesService userDevicePreferencesService)
{
    // 設定を保存してからアプリケーションを終了
    public async Task ExitApplicationAsync()
    {
        logger.LogInformation("ExitApplication呼び出し。設定保存とシャットダウンを試みます。");
        try
        {
            await userDevicePreferencesService.SaveAllSettingsAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "アプリケーション終了時の設定保存中にエラー発生。");
        }

        System.Windows.Application.Current?.Shutdown();
    }
}
