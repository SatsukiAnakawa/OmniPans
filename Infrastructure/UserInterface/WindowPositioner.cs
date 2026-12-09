namespace OmniPans.Infrastructure.UserInterface;

// ウィンドウ表示位置の計算・配置サービス
[SupportedOSPlatform("windows")]
public class WindowPositioner
{
    // マウス水平位置と作業領域下端を基準にフライアウトを配置
    public double PositionFlyout(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        double flyoutWidth = window.ActualWidth;
        double flyoutHeight = window.ActualHeight;
        if (flyoutWidth <= 0 || flyoutHeight <= 0) return window.Left;
        var workArea = SystemParameters.WorkArea;
        var mousePosition = GetMousePosition();

        double targetLeft = mousePosition.X - (flyoutWidth / 2);
        targetLeft = Math.Max(workArea.Left, Math.Min(targetLeft, workArea.Right - flyoutWidth));

        const double taskbarOffset = 5;
        double targetTop = workArea.Bottom - flyoutHeight - taskbarOffset;
        targetTop = Math.Max(workArea.Top, targetTop);

        window.Left = targetLeft;
        window.Top = targetTop;
        return targetLeft;
    }

    // 現在のウィンドウ高さに基づきY座標を再計算
    public void RepositionFlyoutY(Window window, double currentLeft)
    {
        ArgumentNullException.ThrowIfNull(window);
        double flyoutHeight = window.ActualHeight;
        if (flyoutHeight <= 0) return;

        var workArea = SystemParameters.WorkArea;
        const double taskbarOffset = 5;
        double targetTop = workArea.Bottom - flyoutHeight - taskbarOffset;

        window.Top = Math.Max(workArea.Top, targetTop);
        window.Left = currentLeft;
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out Win32Point lpPoint);

    // Win32 API で現在のマウスカーソル座標を取得
    private static System.Windows.Point GetMousePosition()
    {
        return GetCursorPos(out Win32Point lpPoint)
            ? new System.Windows.Point(lpPoint.X, lpPoint.Y)
            : new System.Windows.Point(0, 0);
    }

    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    private struct Win32Point { public int X; public int Y; }
}
