using System.Windows.Controls;

namespace OmniPans.Presentation.Views;

// メニュー項目に応じたDataTemplate選択
public class MenuItemTemplateSelector : DataTemplateSelector
{
    public DataTemplate? HeaderTemplate { get; set; }
    public DataTemplate? SeparatorTemplate { get; set; }
    public DataTemplate? DeviceTemplate { get; set; }

    public override DataTemplate? SelectTemplate(object item, DependencyObject container)
    {
        return item switch
        {
            HeaderMenuItemViewModel => HeaderTemplate,
            SeparatorMenuItemViewModel => SeparatorTemplate,
            HiddenDeviceMenuItemViewModel => DeviceTemplate,
            _ => base.SelectTemplate(item, container)
        };
    }
}
