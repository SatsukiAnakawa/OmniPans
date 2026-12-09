namespace OmniPans.Presentation.Controls;

public partial class InteractiveSlider
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault | FrameworkPropertyMetadataOptions.Journal,
                                           OnValuePropertyChanged_CallUpdates, CoerceValue));

    public double Value { get => (double)GetValue(ValueProperty); set => SetValue(ValueProperty, value); }

    public static readonly DependencyProperty MinimumProperty =
        DependencyProperty.Register(nameof(Minimum), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.None, OnMinMaxChanged_CallUpdates, CoerceMinimum));

    public double Minimum { get => (double)GetValue(MinimumProperty); set => SetValue(MinimumProperty, value); }

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(100.0, FrameworkPropertyMetadataOptions.None, OnMinMaxChanged_CallUpdates, CoerceMaximum));

    public double Maximum { get => (double)GetValue(MaximumProperty); set => SetValue(MaximumProperty, value); }

    private static readonly DependencyPropertyKey FormattedValueTextPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(FormattedValueText), typeof(string), typeof(InteractiveSlider), new FrameworkPropertyMetadata(string.Empty));

    public static readonly DependencyProperty FormattedValueTextProperty = FormattedValueTextPropertyKey.DependencyProperty;

    public string FormattedValueText { get => (string)GetValue(FormattedValueTextProperty); private set => SetValue(FormattedValueTextPropertyKey, value); }

    public static readonly DependencyProperty ValueStringFormatProperty =
        DependencyProperty.Register(nameof(ValueStringFormat), typeof(string), typeof(InteractiveSlider),
            new PropertyMetadata("{0:F0}", OnValuePropertyChanged_CallUpdates));

    public string ValueStringFormat { get => (string)GetValue(ValueStringFormatProperty); set => SetValue(ValueStringFormatProperty, value); }

    public static readonly DependencyProperty ValueTextWidthProperty =
        DependencyProperty.Register(nameof(ValueTextWidth), typeof(double), typeof(InteractiveSlider), new PropertyMetadata(30.0));

    public double ValueTextWidth { get => (double)GetValue(ValueTextWidthProperty); set => SetValue(ValueTextWidthProperty, value); }

    public static readonly DependencyProperty ValueTextFontSizeProperty =
        DependencyProperty.Register(nameof(ValueTextFontSize), typeof(double), typeof(InteractiveSlider), new PropertyMetadata(13.0));

    public double ValueTextFontSize { get => (double)GetValue(ValueTextFontSizeProperty); set => SetValue(ValueTextFontSizeProperty, value); }

    public static readonly DependencyProperty TrackBackgroundBrushProperty =
        DependencyProperty.Register(nameof(TrackBackgroundBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(Brushes.DarkGray, FrameworkPropertyMetadataOptions.AffectsRender));

    public System.Windows.Media.Brush TrackBackgroundBrush { get => (Brush)GetValue(TrackBackgroundBrushProperty); set => SetValue(TrackBackgroundBrushProperty, value); }

    public static readonly DependencyProperty TrackValueBrushProperty =
        DependencyProperty.Register(nameof(TrackValueBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush TrackValueBrush { get => (Brush)GetValue(TrackValueBrushProperty); set => SetValue(TrackValueBrushProperty, value); }

    public static readonly DependencyProperty TrackHeightProperty =
        DependencyProperty.Register(nameof(TrackHeight), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(4.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure, OnVisualRelatedPropertyChanged));

    public double TrackHeight { get => (double)GetValue(TrackHeightProperty); set => SetValue(TrackHeightProperty, value); }

    public static readonly DependencyProperty ThumbBrushProperty =
        DependencyProperty.Register(nameof(ThumbBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(new SolidColorBrush(Colors.Gray), FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush ThumbBrush { get => (Brush)GetValue(ThumbBrushProperty); set => SetValue(ThumbBrushProperty, value); }

    public static readonly DependencyProperty ThumbBorderBrushProperty =
        DependencyProperty.Register(nameof(ThumbBorderBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(new SolidColorBrush(Colors.DarkSlateGray), FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush ThumbBorderBrush { get => (Brush)GetValue(ThumbBorderBrushProperty); set => SetValue(ThumbBorderBrushProperty, value); }

    public static readonly DependencyProperty ThumbMouseOverBrushProperty =
        DependencyProperty.Register(nameof(ThumbMouseOverBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(Brushes.LightGray, FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush ThumbMouseOverBrush { get => (Brush)GetValue(ThumbMouseOverBrushProperty); set => SetValue(ThumbMouseOverBrushProperty, value); }

    public static readonly DependencyProperty ThumbMouseOverBorderBrushProperty =
        DependencyProperty.Register(nameof(ThumbMouseOverBorderBrush), typeof(Brush), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(Brushes.SlateGray, FrameworkPropertyMetadataOptions.AffectsRender));

    public Brush ThumbMouseOverBorderBrush { get => (Brush)GetValue(ThumbMouseOverBorderBrushProperty); set => SetValue(ThumbMouseOverBorderBrushProperty, value); }

    public static readonly DependencyProperty ThumbWidthProperty =
        DependencyProperty.Register(nameof(ThumbWidth), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(8.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure, OnVisualRelatedPropertyChanged));

    public double ThumbWidth { get => (double)GetValue(ThumbWidthProperty); set => SetValue(ThumbWidthProperty, value); }

    public static readonly DependencyProperty ThumbHeightProperty =
        DependencyProperty.Register(nameof(ThumbHeight), typeof(double), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(18.0, FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.AffectsMeasure, OnVisualRelatedPropertyChanged));

    public double ThumbHeight { get => (double)GetValue(ThumbHeightProperty); set => SetValue(ThumbHeightProperty, value); }

    public static readonly DependencyProperty IsDoubleClickToResetEnabledProperty =
        DependencyProperty.Register(nameof(IsDoubleClickToResetEnabled), typeof(bool), typeof(InteractiveSlider), new PropertyMetadata(false));

    public bool IsDoubleClickToResetEnabled { get => (bool)GetValue(IsDoubleClickToResetEnabledProperty); set => SetValue(IsDoubleClickToResetEnabledProperty, value); }

    public static readonly DependencyProperty ResetValueProperty =
        DependencyProperty.Register(nameof(ResetValue), typeof(double), typeof(InteractiveSlider), new PropertyMetadata(0.0));

    public double ResetValue { get => (double)GetValue(ResetValueProperty); set => SetValue(ResetValueProperty, value); }

    public static readonly DependencyProperty KeyboardStepProperty =
        DependencyProperty.Register(nameof(KeyboardStep), typeof(double), typeof(InteractiveSlider), new PropertyMetadata(1.0));

    public double KeyboardStep { get => (double)GetValue(KeyboardStepProperty); set => SetValue(KeyboardStepProperty, value); }

    public static readonly DependencyProperty MouseWheelStepProperty =
        DependencyProperty.Register(nameof(MouseWheelStep), typeof(double), typeof(InteractiveSlider), new PropertyMetadata(2.0));

    public double MouseWheelStep { get => (double)GetValue(MouseWheelStepProperty); set => SetValue(MouseWheelStepProperty, value); }

    public static readonly DependencyProperty CalculatorProperty =
        DependencyProperty.Register(nameof(Calculator), typeof(ISliderVisualsCalculator), typeof(InteractiveSlider),
            new FrameworkPropertyMetadata(new NormalSliderCalculator(), OnVisualRelatedPropertyChanged));

    public ISliderVisualsCalculator Calculator { get => (ISliderVisualsCalculator)GetValue(CalculatorProperty); set => SetValue(CalculatorProperty, value); }

    public static readonly DependencyProperty SliderContainerWidthProperty =
        DependencyProperty.Register(
            name: nameof(SliderContainerWidth),
            propertyType: typeof(double),
            ownerType: typeof(InteractiveSlider),
            typeMetadata: new FrameworkPropertyMetadata(
                defaultValue: 230.0,
                flags: FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange)
        );

    public double SliderContainerWidth { get => (double)GetValue(SliderContainerWidthProperty); set => SetValue(SliderContainerWidthProperty, value); }

    private static void OnValuePropertyChanged_CallUpdates(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is InteractiveSlider slider)
        {
            slider.UpdateSliderVisuals();
            slider.UpdateFormattedValueTextInternal();

            if (e.Property == ValueProperty)
            {
                var args = new RoutedPropertyChangedEventArgs<double>(
                    (double)e.OldValue,
                    (double)e.NewValue,
                    ValueChangedEvent);
                slider.RaiseEvent(args);
            }
        }
    }

    private static void OnMinMaxChanged_CallUpdates(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is InteractiveSlider slider)
        {
            slider.CoerceValue(ValueProperty);
            slider.UpdateSliderVisuals();
            slider.UpdateFormattedValueTextInternal();
        }
    }

    private static void OnVisualRelatedPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is InteractiveSlider slider)
        {
            slider.UpdateSliderVisuals();
        }
    }

    private static object CoerceValue(DependencyObject d, object baseValue)
    {
        if (d is InteractiveSlider s && baseValue is double v)
        {
            return Math.Clamp(v, s.Minimum, s.Maximum);
        }
        return baseValue;
    }

    private static object CoerceMinimum(DependencyObject d, object baseValue)
    {
        if (d is InteractiveSlider s && baseValue is double v)
        {
            return Math.Min(v, s.Maximum);
        }
        return baseValue;
    }

    private static object CoerceMaximum(DependencyObject d, object baseValue)
    {
        if (d is InteractiveSlider s && baseValue is double v)
        {
            return Math.Max(v, s.Minimum);
        }
        return baseValue;
    }
}
