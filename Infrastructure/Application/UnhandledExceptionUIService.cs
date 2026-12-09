namespace OmniPans.Infrastructure.Application;

// UIスレッドの未処理例外をユーザーへ通知するサービス
public class UnhandledExceptionUIService(ILogger<UnhandledExceptionUIService> logger)
{
    public void HandleUiThreadException(Exception exception)
    {
        logger.LogCritical(exception, "未処理の例外発生 (UIスレッド)。");
        try
        {
            MessageBox.Show(
                LocalizationManager.Format("String.Dialog.UnhandledErrorFormat", exception.Message),
                LocalizationManager.GetString("String.Dialog.AppErrorTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        catch (Exception dialogEx)
        {
            logger.LogError(dialogEx, "エラーダイアログ表示失敗 (HandleUiThreadException)。");
        }
    }
}
