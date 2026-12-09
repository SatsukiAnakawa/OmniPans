namespace OmniPans.Infrastructure.UserInterface;

// WPF Dispatcher を介したUIスレッド実行ラッパー
public class WpfDispatcherService(Dispatcher dispatcher)
{
    public Dispatcher Dispatcher { get; } = dispatcher;

    public void BeginInvoke(Action action) => Dispatcher.BeginInvoke(action, DispatcherPriority.DataBind);

    // UIスレッド上なら即時実行、別スレッドなら同期ディスパッチ
    public void Invoke(Action action)
    {
        ArgumentNullException.ThrowIfNull(action);
        if (Dispatcher.CheckAccess())
        {
            action();
        }
        else
        {
            Dispatcher.Invoke(action);
        }
    }

    public Task InvokeAsync(Action action) => Dispatcher.InvokeAsync(action, DispatcherPriority.DataBind).Task;
}
