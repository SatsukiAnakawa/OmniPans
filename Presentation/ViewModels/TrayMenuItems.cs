namespace OmniPans.Presentation.ViewModels;

// トレイメニュー項目の共通インターフェース
public interface IMenuItemViewModel { }

// クリック不可のヘッダーメニュー項目
public record HeaderMenuItemViewModel(string Header) : IMenuItemViewModel;

// 再表示可能な非表示デバイスのメニュー項目
public record HiddenDeviceMenuItemViewModel(string DeviceId, string Header) : IMenuItemViewModel;

// 区切り線メニュー項目のViewModel
public class SeparatorMenuItemViewModel : IMenuItemViewModel
{
    public static SeparatorMenuItemViewModel Instance { get; } = new();

    private SeparatorMenuItemViewModel() { }
}

