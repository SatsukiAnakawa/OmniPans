namespace OmniPans.Presentation.ViewModels;

// タスクトレイコンテキストメニューのViewModel
[SupportedOSPlatform("windows")]
public partial class TrayMenuViewModel(
    StartupService startupService,
    UserDevicePreferencesService userDevicePreferencesService,
    AudioDeviceMonitor audioDeviceMonitor,
    ApplicationLifecycleService applicationLifecycleService,
    DeviceFilter deviceFilter) : ObservableObject
{
    [ObservableProperty]
    private bool _isStartupEnabled;

    [ObservableProperty]
    private ObservableCollection<IMenuItemViewModel> _hiddenDeviceMenuItems = [];

    [ObservableProperty]
    private bool _hasHiddenDeviceItems;

    public bool IsJapaneseSelected => LocalizationManager.CurrentLanguage == LocalizationManager.Japanese;
    public bool IsEnglishSelected => LocalizationManager.CurrentLanguage == LocalizationManager.English;

    [RelayCommand]
    private void ToggleStartup(bool isEnabled)
    {
        startupService.SetEnabled(isEnabled);
    }

    // 非表示解除とデバイス一覧・メニュー項目の再構築
    [RelayCommand]
    private void UnhideDevice(string? deviceId)
    {
        if (string.IsNullOrEmpty(deviceId)) return;
        userDevicePreferencesService.SetUserHiddenPreference(deviceId, false);
        audioDeviceMonitor.RefreshDeviceList();
        LoadMenuItems();
    }

    [RelayCommand]
    private void SetLanguage(string? languageCode)
    {
        LocalizationManager.SetLanguage(languageCode);
        OnPropertyChanged(nameof(IsJapaneseSelected));
        OnPropertyChanged(nameof(IsEnglishSelected));
        LoadMenuItems();
    }

    [RelayCommand]
    private async Task ExitApplicationAsync()
    {
        await applicationLifecycleService.ExitApplicationAsync();
    }

    // メニュー表示直前の項目更新
    public void LoadMenuItems()
    {
        IsStartupEnabled = startupService.IsEnabled();
        OnPropertyChanged(nameof(IsJapaneseSelected));
        OnPropertyChanged(nameof(IsEnglishSelected));
        var hiddenDevices = deviceFilter.GetHiddenDeviceInfos().ToList();

        var menuItems = new List<IMenuItemViewModel>();
        if (hiddenDevices.Any())
        {
            menuItems.Add(new HeaderMenuItemViewModel(LocalizationManager.GetString("String.TrayMenu.HiddenDevicesHeader")));
            menuItems.AddRange(hiddenDevices.Select(d => new HiddenDeviceMenuItemViewModel(d.Id, d.FriendlyName)));
        }

        HiddenDeviceMenuItems = new ObservableCollection<IMenuItemViewModel>(menuItems);
        HasHiddenDeviceItems = hiddenDevices.Any();
    }
}
