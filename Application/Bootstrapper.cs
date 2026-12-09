namespace OmniPans.Application;

// アプリケーション起動処理とDIコンテナ構築
public class Bootstrapper : IDisposable
{
    private ServiceProvider? _serviceProvider;
    private bool _isDisposed;
    public IServiceProvider? ServiceProvider => _serviceProvider;
    public IConfiguration? Configuration { get; private set; }

    // アプリケーション起動とサービス初期化
    public void Run()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();
        string logFilePath = Path.Combine(AppConstants.AppDataDirectory, "logs", "omnipans_log_.txt");

        var readerOptions = new ConfigurationReaderOptions();
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(Configuration, readerOptions)
            .WriteTo.File(logFilePath,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 7,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] [{SourceContext}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();
        Log.Information("OmniPans アプリケーション起動処理開始...");
        System.Windows.Application.Current.ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var services = new ServiceCollection();
        ConfigureServices(services);
        _serviceProvider = services.BuildServiceProvider();

        CreateAndSetMainWindow();
        InitializeGlobalServices();

        var taskbarIconService = _serviceProvider.GetRequiredService<TaskbarIconService>();
        try
        {
            Log.Information("TaskbarIconServiceの初期化を開始します。");
            taskbarIconService.Initialize();
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "TaskbarIconServiceの初期化中に致命的なエラーが発生しました。");
            string errorTitle = LocalizationManager.GetString("String.Dialog.StartupErrorTitle");
            string initErrorMessage = LocalizationManager.GetString("String.Dialog.TaskbarInitError");
            string fullErrorMessage = LocalizationManager.Format("String.Dialog.CriticalErrorFormat", initErrorMessage, ex.Message);
            MessageBox.Show(fullErrorMessage, errorTitle, MessageBoxButton.OK, MessageBoxImage.Error);
            _serviceProvider.GetRequiredService<ApplicationLifecycleService>().ExitApplicationAsync().GetAwaiter().GetResult();
            return;
        }
        Log.Information("OmniPans アプリケーション起動成功。");
    }

    // DIコンテナへのサービス登録
    private void ConfigureServices(IServiceCollection services)
    {
        if (Configuration is null)
        {
            throw new InvalidOperationException("Configuration is not initialized.");
        }

        var behaviorConfig = new BehaviorConfig();
        Configuration.GetSection("Behavior").Bind(behaviorConfig);
        services.AddSingleton(behaviorConfig);

        services.AddSingleton(Configuration);
        services.AddSingleton<IMessenger>(WeakReferenceMessenger.Default);
        services.AddAppLoggingServices();
        string appDataPath = AppConstants.AppDataDirectory;
        string userSettingsPath = Path.Combine(appDataPath, AppConstants.UserSettingsFileName);
        try
        {
            Directory.CreateDirectory(appDataPath);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "AppDataフォルダの作成に失敗しました。");
        }

        services.AddAppUserSettingsServices(userSettingsPath);
        services.AddAppApplicationServices();
        services.AddAppAudioServices();
    }

    // トレイ常駐用の不可視ホストウィンドウを設定
    private static void CreateAndSetMainWindow()
    {
        var invisibleWindow = new Window
        {
            Width = 0,
            Height = 0,
            WindowStyle = WindowStyle.None,
            ShowInTaskbar = false,
            ShowActivated = false,
            AllowsTransparency = true,
            Background = Brushes.Transparent
        };
        invisibleWindow.Show();
        invisibleWindow.Hide();
        System.Windows.Application.Current.MainWindow = invisibleWindow;
    }

    // Appインスタンスへのグローバルサービス設定
    private void InitializeGlobalServices()
    {
        if (System.Windows.Application.Current is App app && _serviceProvider is not null)
        {
            app.AppLogger = _serviceProvider.GetService<ILoggerFactory>()?.CreateLogger(AppConstants.MainLoggerName);
            app.UnhandledExceptionUIService = _serviceProvider.GetService<UnhandledExceptionUIService>();
            app.AppLogger?.LogInformation("グローバルサービスをAppインスタンスに設定しました。");
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed) return;
        if (disposing)
        {
            (_serviceProvider as IDisposable)?.Dispose();
        }

        _isDisposed = true;
    }
}
