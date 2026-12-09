namespace OmniPans.Infrastructure.Audio;

// ユーザー設定に基づき表示対象のオーディオデバイスを抽出
public class DeviceFilter(
    UserDevicePreferencesService userDevicePreferencesService,
    DeviceFriendlyNameCache nameCache)
{
    // 表示対象デバイスのみを返し、非表示デバイスは破棄
    public IEnumerable<MMDevice> GetDisplayableDevices(IEnumerable<MMDevice> allActiveDevices)
    {
        foreach (var device in allActiveDevices)
        {
            if (!userDevicePreferencesService.GetDeviceSettings(device.ID).IsUserHidden)
            {
                yield return device;
            }
            else
            {
                device.Dispose();
            }
        }
    }

    public IEnumerable<(string Id, string FriendlyName)> GetHiddenDeviceInfos()
    {
        var hiddenDeviceIds = userDevicePreferencesService.GetHiddenDeviceIds();
        var hiddenDevices = new List<(string Id, string FriendlyName)>();

        foreach (var deviceId in hiddenDeviceIds)
        {
            hiddenDevices.Add((deviceId, nameCache.GetFriendlyName(deviceId)));
        }
        return hiddenDevices;
    }
}
