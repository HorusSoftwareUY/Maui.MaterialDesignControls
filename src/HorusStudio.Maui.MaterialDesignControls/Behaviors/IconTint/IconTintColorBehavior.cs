#nullable enable

namespace HorusStudio.Maui.MaterialDesignControls.Behaviors;

/// <summary>
/// A behavior that allows you to tint an icon with a specified <see cref="Color">color</see>.
/// </summary>
public partial class IconTintColorBehavior : PlatformBehavior<View>
{
    /// <summary>
    /// The backing store for the <see cref="TintColor">TintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TintColorProperty =
        BindableProperty.Create(nameof(TintColor), typeof(Color), typeof(IconTintColorBehavior), default);

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> used to tint the icon.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public Color? TintColor
    {
        get => (Color?)GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsEnabledProperty =
        BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(IconTintColorBehavior), true);

    /// <summary>
    /// Gets or sets whether the icon is tinted with <see cref="TintColor">TintColor</see>.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }
}

