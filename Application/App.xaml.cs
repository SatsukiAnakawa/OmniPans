[assembly: ThemeInfo(
    ResourceDictionaryLocation.None,
    ResourceDictionaryLocation.SourceAssembly
)]

namespace OmniPans;

// アプリケーションのエントリーポイントとグローバル例外処理
public partial class App : System.Windows.Application
{
    private System.Threading.Mutex? _mutex;
    private Bootstrapper? _bootstrapper;
    internal Microsoft.Extensions.Logging.ILogger? AppLogger { get; set; }
    internal UnhandledExceptionUIService? UnhandledExceptionUIService { get; set; }

    // 起動時の二重起動防止と初期化
    protected override void OnStartup(StartupEventArgs e)
    {
        LocalizationManager.Initialize();

        _mutex = new System.Threading.Mutex(true, AppConstants.MutexName, out bool createdNew);
        if (!createdNew)
        {
            MessageBox.Show(
                LocalizationManager.GetString("String.Dialog.AlreadyRunningMessage"),
                LocalizationManager.GetString("String.Dialog.AlreadyRunningTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            _mutex?.Dispose();
            _mutex = null;
            Shutdown();
            return;
        }

        this.DispatcherUnhandledException += App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        base.OnStartup(e);

        try
        {
            _bootstrapper = new Bootstrapper();
            _bootstrapper.Run();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "ブートストラッパーの初期化中に致命的なエラーが発生しました。");
            MessageBox.Show(
                LocalizationManager.Format("String.Dialog.BootstrapErrorFormat", ex.Message),
                LocalizationManager.GetString("String.Dialog.StartupErrorTitle"),
                MessageBoxButton.OK,
                MessageBoxImage.Error);
            Shutdown(1);
        }
    }

    // 終了時のリソース解放とログフラッシュ
    protected override void OnExit(ExitEventArgs e)
    {
        _mutex?.ReleaseMutex();
        _mutex?.Dispose();
        _mutex = null;

        AppLogger?.LogInformation("アプリケーション終了処理開始...");
        this.DispatcherUnhandledException -= App_DispatcherUnhandledException;
        AppDomain.CurrentDomain.UnhandledException -= CurrentDomain_UnhandledException;
        AppLogger?.LogInformation("グローバル例外ハンドラ登録解除。");

        _bootstrapper?.Dispose();
        Log.CloseAndFlush();
        base.OnExit(e);
    }

    // UIスレッドの未処理例外ハンドリング
    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        UnhandledExceptionUIService?.HandleUiThreadException(e.Exception);
        e.Handled = true;
    }

    // 非UIスレッドの未処理例外ハンドリング
    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        const string message = "ハンドルされていない重大なエラーが発生しました (非UIスレッド)。";
        if (e.ExceptionObject is Exception ex)
        {
            AppLogger?.LogCritical(ex, "{Message} IsTerminating: {IsTerminating}", message, e.IsTerminating);
        }
        else
        {
            AppLogger?.LogCritical("{Message} ExceptionObject: {ExceptionObject}, IsTerminating: {IsTerminating}", message, e.ExceptionObject, e.IsTerminating);
        }

        try
        {
            Log.CloseAndFlush();
        }
        catch (Exception flushEx)
        {
            AppLogger?.LogError(flushEx, "Serilogのフラッシュ失敗 (CurrentDomain_UnhandledException)。");
        }
    }
}
