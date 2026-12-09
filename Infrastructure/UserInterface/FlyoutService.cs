namespace OmniPans.Infrastructure.UserInterface;

// フライアウトウィンドウの表示とライフサイクル管理サービス
[SupportedOSPlatform("windows")]
public class FlyoutService(
    ILogger<FlyoutService> logger,
    Func<FlyoutViewModel> flyoutViewModelFactory,
    WindowPositioner windowPositioner) : IDisposable
{
    private FlyoutWindow? _flyoutWindow;
    private double? _currentFlyoutLeft;
    private bool _isDisposed;

    // 未表示なら生成して表示、表示中ならアクティブ化
    public void ToggleFlyoutWindow()
    {
        if (_isDisposed)
        {
            logger.LogWarning("破棄されたFlyoutServiceが呼び出されました。");
            return;
        }

        if (_flyoutWindow is not null && _flyoutWindow.IsVisible)
        {
            _flyoutWindow.Activate();
            return;
        }

        try
        {
            var viewModel = flyoutViewModelFactory();
            _flyoutWindow = new FlyoutWindow { DataContext = viewModel };

            _flyoutWindow.MaxHeight = SystemParameters.WorkArea.Height - 10;

            _flyoutWindow.Closed += OnFlyoutWindow_Closed;
            _flyoutWindow.SizeChanged += OnFlyoutWindow_SizeChanged;

            _flyoutWindow.Opacity = 0;
            _flyoutWindow.Show();
            _flyoutWindow.UpdateLayout();
            _currentFlyoutLeft = windowPositioner.PositionFlyout(_flyoutWindow);

            _flyoutWindow.Opacity = 1;
            _flyoutWindow.Activate();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "FlyoutWindowの作成または表示中にエラーが発生しました。");
            CleanupCurrentWindow();
        }
    }

    private void OnFlyoutWindow_Closed(object? sender, EventArgs e)
    {
        logger.LogInformation("FlyoutWindowが閉じられました。リソースをクリーンアップします。");
        CleanupCurrentWindow();
    }

    // 高さ変化時にタスクバー基準のY座標を再配置
    private void OnFlyoutWindow_SizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_flyoutWindow is null || !_flyoutWindow.IsVisible || _currentFlyoutLeft is null || !e.HeightChanged)
        {
            return;
        }
        windowPositioner.RepositionFlyoutY(_flyoutWindow, _currentFlyoutLeft.Value);
    }

    // ウィンドウのイベント購読解除と DataContext の破棄
    private void CleanupCurrentWindow()
    {
        if (_flyoutWindow is null) return;
        _flyoutWindow.Closed -= OnFlyoutWindow_Closed;
        _flyoutWindow.SizeChanged -= OnFlyoutWindow_SizeChanged;

        if (_flyoutWindow.DataContext is IDisposable disposable)
        {
            disposable.Dispose();
        }
        _flyoutWindow = null;
        _currentFlyoutLeft = null;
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
            System.Windows.Application.Current?.Dispatcher.Invoke(() =>
            {
                _flyoutWindow?.Close();
                CleanupCurrentWindow();
            });
            logger.LogInformation("FlyoutService の破棄処理が完了しました。");
        }
        _isDisposed = true;
    }
}
