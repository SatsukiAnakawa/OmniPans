namespace OmniPans.Presentation.Messages;

// デバイス非表示要求メッセージ
public record HideDeviceRequestMessage(string DeviceId);

// OSパン外部変更の通知メッセージ
public record OsPanChangedMessage(string DeviceId, double NewPan);

// OS音量外部変更の通知メッセージ
public record OsVolumeChangedMessage(string DeviceId, double NewVolume);

