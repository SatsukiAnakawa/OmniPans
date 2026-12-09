using System.Windows.Controls;

namespace OmniPans.Infrastructure.UserInterface;

// タスクバーアイコンの表示と操作管理サービス
[SupportedOSPlatform("windows")]
public class TaskbarIconService(
    ILogger<TaskbarIconService> logger,
    FlyoutService flyoutService,
    IServiceProvider serviceProvider) : IDisposable
{
    private TaskbarIcon? _taskbarIcon;
    private TrayMenuViewModel? _trayMenuViewModel;
    private bool _isDisposed;

    // タスクバーアイコンの初期化と表示
    public void Initialize()
    {
        _trayMenuViewModel = serviceProvider.GetRequiredService<TrayMenuViewModel>();
        var contextMenu = (ContextMenu)System.Windows.Application.Current.FindResource(AppConstants.TrayContextMenuResourceKey);

        _taskbarIcon = new TaskbarIcon
        {
            IconSource = new BitmapImage(new Uri(AppConstants.AppIconUri)),
            ToolTipText = AppConstants.AppName,
            DataContext = _trayMenuViewModel,
            ContextMenu = contextMenu,
            MenuActivation = PopupActivationMode.RightClick
        };
        _taskbarIcon.TrayLeftMouseDown += OnTrayLeftMouseDown;
        _taskbarIcon.TrayContextMenuOpen += OnTrayContextMenuOpen;

        logger.LogInformation("TaskbarIconService 初期化、TaskbarIcon設定完了。");
    }

    private void OnTrayLeftMouseDown(object sender, RoutedEventArgs e)
    {
        flyoutService.ToggleFlyoutWindow();
    }

    // メニュー表示直前に項目を最新化
    private void OnTrayContextMenuOpen(object sender, RoutedEventArgs e)
    {
        _trayMenuViewModel?.LoadMenuItems();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
        {
            return;
        }

        if (disposing && _taskbarIcon is not null)
        {
            _taskbarIcon.TrayLeftMouseDown -= OnTrayLeftMouseDown;
            _taskbarIcon.TrayContextMenuOpen -= OnTrayContextMenuOpen;
            _taskbarIcon.Dispose();
            _taskbarIcon = null;
            logger.LogInformation("TaskbarIconService破棄、TaskbarIconリソース解放完了。");
        }

        _isDisposed = true;
    }
}
