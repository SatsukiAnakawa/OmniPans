using System.Windows.Controls;

namespace OmniPans.Presentation.Controls;

// マウス・キーボード操作対応のカスタムスライダー
[TemplatePart(Name = PartSliderContainer, Type = typeof(Grid))]
[TemplatePart(Name = PartTrackBackground, Type = typeof(Border))]
[TemplatePart(Name = PartTrackValue, Type = typeof(Border))]
[TemplatePart(Name = PartThumb, Type = typeof(Border))]
public partial class InteractiveSlider : Control
{
    public static readonly RoutedEvent ValueChangedEvent =
        EventManager.RegisterRoutedEvent(
            name: nameof(ValueChanged),
            routingStrategy: RoutingStrategy.Bubble,
            handlerType: typeof(RoutedPropertyChangedEventHandler<double>),
            ownerType: typeof(InteractiveSlider));

    public event RoutedPropertyChangedEventHandler<double> ValueChanged
    {
        add { AddHandler(ValueChangedEvent, value); }
        remove { RemoveHandler(ValueChangedEvent, value); }
    }

    private const string PartSliderContainer = "PART_SliderContainer";
    private const string PartTrackBackground = "PART_TrackBackground";
    private const string PartTrackValue = "PART_TrackValue";
    private const string PartThumb = "PART_Thumb";

    private Grid? _sliderContainerElement;
    private Border? _trackValueElement;
    private Border? _thumbElement;

    static InteractiveSlider()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(InteractiveSlider), new FrameworkPropertyMetadata(typeof(InteractiveSlider)));
    }

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (_sliderContainerElement is not null)
        {
            _sliderContainerElement.SizeChanged -= OnSliderContainerSizeChanged;
        }

        _sliderContainerElement = GetTemplateChild(PartSliderContainer) as Grid;
        _trackValueElement = GetTemplateChild(PartTrackValue) as Border;
        _thumbElement = GetTemplateChild(PartThumb) as Border;

        if (_sliderContainerElement is not null)
        {
            _sliderContainerElement.SizeChanged += OnSliderContainerSizeChanged;
        }

        UpdateSliderVisuals();
        UpdateFormattedValueTextInternal();
        UpdateVisualState(false);
    }

    private void OnSliderContainerSizeChanged(object sender, SizeChangedEventArgs e)
    {
        UpdateSliderVisuals();
    }
}
