namespace OmniPans.Presentation.ViewModels;

// フライアウト表示デバイス一覧のViewModel
public partial class FlyoutViewModel : ObservableObject, IRecipient<HideDeviceRequestMessage>, IDisposable
{
    private readonly ILogger<FlyoutViewModel> _logger;
    private readonly AudioDeviceMonitor _audioDeviceMonitor;
    private readonly Func<DisplayedDevice, DeviceViewModel> _createDeviceViewModel;
    private readonly UserDevicePreferencesService _userDevicePreferencesService;
    private readonly WpfDispatcherService _dispatcherService;
    private readonly IMessenger _messenger;
    private bool _isDisposed;

    [ObservableProperty]
    private ObservableCollection<DeviceViewModel> _deviceViewModels = new();

    [ObservableProperty]
    private bool _hasVisibleDevices;

    public bool NoVisibleDevicesMessageIsVisible => !HasVisibleDevices;

    public FlyoutViewModel(
        ILogger<FlyoutViewModel> logger,
        AudioDeviceMonitor audioDeviceMonitor,
        UserDevicePreferencesService userDevicePreferencesService,
        Func<DisplayedDevice, DeviceViewModel> createDeviceViewModel,
        WpfDispatcherService dispatcherService,
        IMessenger messenger)
    {
        _logger = logger;
        _audioDeviceMonitor = audioDeviceMonitor;
        _userDevicePreferencesService = userDevicePreferencesService;
        _createDeviceViewModel = createDeviceViewModel;
        _dispatcherService = dispatcherService;
        _messenger = messenger;

        if (_audioDeviceMonitor.DisplayDevices is INotifyCollectionChanged notifyingCollection)
        {
            notifyingCollection.CollectionChanged += OnDisplayDevicesChanged;
        }

        _messenger.Register(this);
        UpdateDeviceViewModels(_audioDeviceMonitor.DisplayDevices);
    }

    // デバイス非表示要求メッセージの受信処理
    public void Receive(HideDeviceRequestMessage message)
    {
        var deviceVmToHide = DeviceViewModels.FirstOrDefault(vm => vm.Id == message.DeviceId);
        if (deviceVmToHide is not null)
        {
            HideDeviceRequested(deviceVmToHide);
        }
    }

    // 表示デバイスコレクション変更時のUI同期
    private void OnDisplayDevicesChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        _dispatcherService.Invoke(() =>
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    if (e.NewItems is not null)
                    {
                        foreach (DisplayedDevice newDevice in e.NewItems)
                        {
                            var newVm = _createDeviceViewModel(newDevice);
                            DeviceViewModels.Insert(e.NewStartingIndex, newVm);
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    if (e.OldItems is not null)
                    {
                        foreach (DisplayedDevice oldDevice in e.OldItems)
                        {
                            var vmToRemove = DeviceViewModels.FirstOrDefault(vm => vm.Id == oldDevice.Id);
                            if (vmToRemove is not null)
                            {
                                vmToRemove.Dispose();
                                DeviceViewModels.Remove(vmToRemove);
                            }
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Reset:
                    foreach (var vm in DeviceViewModels)
                    {
                        vm.Dispose();
                    }
                    DeviceViewModels.Clear();
                    UpdateDeviceViewModels(_audioDeviceMonitor.DisplayDevices);
                    break;
            }

            HasVisibleDevices = DeviceViewModels.Any();
        });
    }

    partial void OnHasVisibleDevicesChanged(bool value) => OnPropertyChanged(nameof(NoVisibleDevicesMessageIsVisible));

    // 表示デバイスリストからのViewModel再構築
    private void UpdateDeviceViewModels(ReadOnlyObservableCollection<DisplayedDevice> displayDevices)
    {
        var newDeviceVms = displayDevices
            .Select(device => _createDeviceViewModel(device))
            .ToList();

        DeviceViewModels = new ObservableCollection<DeviceViewModel>(newDeviceVms);
        HasVisibleDevices = newDeviceVms.Any();
    }

    // 非表示設定の保存とデバイス一覧更新
    private void HideDeviceRequested(DeviceViewModel deviceViewModel)
    {
        _logger.LogInformation("デバイス '{DeviceName}' (ID: {DeviceId}) の非表示リクエストを処理します。", deviceViewModel.FriendlyName, deviceViewModel.Id);
        _userDevicePreferencesService.SetUserHiddenPreference(deviceViewModel.Id, true);
        _audioDeviceMonitor.RefreshDeviceList();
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
            if (_audioDeviceMonitor.DisplayDevices is INotifyCollectionChanged notifyingCollection)
            {
                notifyingCollection.CollectionChanged -= OnDisplayDevicesChanged;
            }

            _messenger.UnregisterAll(this);

            foreach (var vm in DeviceViewModels)
            {
                vm.Dispose();
            }
        }

        _isDisposed = true;
    }
}
