namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// This class is a custom control that helps map some new Slider properties.
/// </summary>
internal class CustomSlider : Slider
{
    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="TrackHeight">TrackHeight</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrackHeightProperty = BindableProperty.Create(nameof(TrackHeight), typeof(int), typeof(CustomSlider), defaultValue: 16);

    /// <summary>
    /// The backing store for the <see cref="TrackCornerRadius">TrackCornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrackCornerRadiusProperty = BindableProperty.Create(nameof(TrackCornerRadius), typeof(int), typeof(CustomSlider), defaultValue: 10);

    /// <summary>
    /// The backing store for the <see cref="UserInteractionEnabled">UserInteractionEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty UserInteractionEnabledProperty = BindableProperty.Create(nameof(UserInteractionEnabled), typeof(bool), typeof(CustomSlider), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="ThumbBackgroundColor">ThumbBackgroundColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbBackgroundColorProperty = BindableProperty.Create(nameof(ThumbBackgroundColor), typeof(Color), typeof(CustomSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="ThumbWidth">ThumbWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbWidthProperty = BindableProperty.Create(nameof(ThumbWidth), typeof(int), typeof(CustomSlider), defaultValue: 4);

    /// <summary>
    /// The backing store for the <see cref="ThumbHeight">ThumbHeight</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbHeightProperty = BindableProperty.Create(nameof(ThumbHeight), typeof(int), typeof(CustomSlider), defaultValue: 44);

    #endregion

    #region Properties

    /// <summary>
    /// Gets or sets whether user interaction is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool UserInteractionEnabled
    {
        get => (bool)GetValue(UserInteractionEnabledProperty);
        set => SetValue(UserInteractionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the track height of the slider.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 16
    /// </default>
    public int TrackHeight
    {
        get => (int)GetValue(TrackHeightProperty);
        set => SetValue(TrackHeightProperty, value);
    }

    /// <summary>
    /// Gets or sets the track corner radius of the slider.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 10
    /// </default>
    public int TrackCornerRadius
    {
        get => (int)GetValue(TrackCornerRadiusProperty);
        set => SetValue(TrackCornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the color of the thumb shadow.
    /// Set it to the background color of the slider's container.
    /// </summary>
    public Color ThumbBackgroundColor
    {
        get => (Color)GetValue(ThumbBackgroundColorProperty);
        set => SetValue(ThumbBackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the thumb width.
    /// </summary>
    /// <default>
    /// 4
    /// </default>
    public int ThumbWidth
    {
        get => (int)GetValue(ThumbWidthProperty);
        set => SetValue(ThumbWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the thumb height.
    /// </summary>
    /// <default>
    /// 44
    /// </default>
    public int ThumbHeight
    {
        get => (int)GetValue(ThumbHeightProperty);
        set => SetValue(ThumbHeightProperty, value);
    }

    #endregion
}
