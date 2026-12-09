namespace OmniPans.Application;

// アプリケーション層サービスのDI登録拡張
public static class ApplicationServicesExtensions
{
    public static IServiceCollection AddAppApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<ApplicationLifecycleService>();
        services.AddSingleton<StartupService>();
        services.AddSingleton<UnhandledExceptionUIService>();
        services.AddSingleton<TaskbarIconService>();
        services.AddSingleton<WindowPositioner>();
        services.AddSingleton(provider =>
            new WpfDispatcherService(System.Windows.Application.Current.Dispatcher));

        services.AddTransient<FlyoutViewModel>();
        services.AddTransient<TrayMenuViewModel>();

        services.AddSingleton<Func<DisplayedDevice, DeviceViewModel>>(provider =>
            device => new DeviceViewModel(
                device,
                provider.GetRequiredService<AudioEndpointController>(),
                provider.GetRequiredService<UserDevicePreferencesService>(),
                provider.GetRequiredService<UserInteractionTracker>(),
                provider.GetRequiredService<IMessenger>(),
                provider.GetRequiredService<ILogger<DeviceViewModel>>()
            ));

        services.AddSingleton<Func<string, OsNotificationHandler>>(provider =>
        {
            var dispatcher = provider.GetRequiredService<WpfDispatcherService>();
            var tracker = provider.GetRequiredService<UserInteractionTracker>();
            var messenger = provider.GetRequiredService<IMessenger>();
            var config = provider.GetRequiredService<BehaviorConfig>();

            return deviceId => new OsNotificationHandler(
                deviceId,
                dispatcher,
                tracker,
                messenger,
                config.OsVolumeNotificationDebounceMs,
                config.UserInteractionGracePeriodMs
            );
        });

        services.AddSingleton(provider =>
            new FlyoutService(
                provider.GetRequiredService<ILogger<FlyoutService>>(),
                () => provider.GetRequiredService<FlyoutViewModel>(),
                provider.GetRequiredService<WindowPositioner>()
            ));

        return services;
    }
}

// オーディオ関連サービスのDI登録拡張
public static class AudioServiceExtensions
{
    public static IServiceCollection AddAppAudioServices(this IServiceCollection services)
    {
        services.AddSingleton<CoreAudioDeviceService>();
        services.AddSingleton<AudioEndpointController>();
        services.AddSingleton<AudioDeviceStateReader>();
        services.AddSingleton<DeviceFriendlyNameCache>();

        services.AddSingleton(provider =>
            new PanChangeNotifier(
                provider.GetRequiredService<ILogger<PanChangeNotifier>>(),
                provider.GetRequiredService<CoreAudioDeviceService>(),
                provider.GetRequiredService<WpfDispatcherService>(),
                provider.GetRequiredService<IMessenger>(),
                provider.GetRequiredService<BehaviorConfig>()
            ));

        services.AddSingleton<DeviceFilter>();

        services.AddSingleton(provider =>
            new AudioDeviceMonitor(
                provider.GetRequiredService<ILogger<AudioDeviceMonitor>>(),
                provider.GetRequiredService<ILoggerFactory>(),
                provider.GetRequiredService<CoreAudioDeviceService>(),
                provider.GetRequiredService<WpfDispatcherService>(),
                provider.GetRequiredService<DeviceFilter>(),
                provider.GetRequiredService<Func<string, OsNotificationHandler>>(),
                provider.GetRequiredService<DeviceFriendlyNameCache>(),
                provider.GetRequiredService<PanChangeNotifier>()
            ));

        return services;
    }
}

// ロギングサービスのDI登録拡張
public static class LoggingServiceExtensions
{
    public static IServiceCollection AddAppLoggingServices(this IServiceCollection services)
    {
        services.AddLogging(loggingBuilder =>
        {
            loggingBuilder.ClearProviders();
            loggingBuilder.AddSerilog(dispose: true);
        });
        return services;
    }
}

// ユーザー設定関連サービスのDI登録拡張
public static class UserSettingsServiceExtensions
{
    public static IServiceCollection AddAppUserSettingsServices(this IServiceCollection services, string devicePreferencesFilePath)
    {
        ArgumentException.ThrowIfNullOrEmpty(devicePreferencesFilePath);

        services.AddSingleton(provider =>
            new DeviceSettingsManager(
                provider.GetRequiredService<ILogger<DeviceSettingsManager>>(),
                devicePreferencesFilePath
            ));

        services.AddSingleton(provider =>
        {
            var settingsManager = provider.GetRequiredService<DeviceSettingsManager>();
            var initialSettings = settingsManager.LoadSettings() ?? [];

            return new UserDevicePreferencesService(
                settingsManager,
                provider.GetRequiredService<ILogger<UserDevicePreferencesService>>(),
                provider.GetRequiredService<AudioDeviceStateReader>(),
                provider.GetRequiredService<BehaviorConfig>(),
                initialSettings
            );
        });

        services.AddSingleton<UserInteractionTracker>();
        return services;
    }
}
