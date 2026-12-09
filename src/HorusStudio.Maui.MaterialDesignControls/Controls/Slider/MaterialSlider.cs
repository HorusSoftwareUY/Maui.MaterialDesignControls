using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Shapes;
using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Converters;
using Slider = Microsoft.Maui.Controls.Slider;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Sliders let users make selections from a range of values and follow Material Design Guidelines. <see href="https://m3.material.io/components/sliders/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSlider.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialSlider
///     Label="Only label"
///     Value="{Binding Value}"
///     BackgroundColor="{x:Static material:MaterialLightTheme.SurfaceContainer}" /&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var slider = new MaterialSlider
/// {
///     Label = "Slider",
///     Value = 0.5
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SliderPage.xaml)
/// 
/// </example>
public class MaterialSlider : ContentView
{
    #region Attributes

    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text };
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultThumbColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultActiveTrackColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultInactiveTrackColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.SecondaryContainer, Dark = MaterialDarkTheme.SecondaryContainer }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultValueIndicatorBackgroundColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.InverseSurface, Dark = MaterialDarkTheme.InverseSurface }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultValueIndicatorTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.InverseOnSurface, Dark = MaterialDarkTheme.InverseOnSurface }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyMedium;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultValueIndicatorFontSize = _ => MaterialFontSize.BodyMedium;
    private const string DefaultValueIndicatorFormat = "{0:0.00}";
    private const int DefaultThumbWidth = 4;
    private const int DefaultValueIndicatorSize = 44;
    private const int DefaultThumbHeight = 44;

    private bool _isDragging;
    private bool _minimumImageIsVisible;
    private bool _minimumLabelIsVisible;
    private bool _maximumImageIsVisible;
    private bool _maximumLabelIsVisible;

    #endregion Attributes

    #region Layout

    private readonly MaterialLabel _minimumLabel;
    private readonly Image _minimumImage;
    private readonly CustomSlider _slider;
    private readonly MaterialLabel _maximumLabel;
    private readonly Image _maximumImage;
    private readonly Image _backgroundImage;
    private readonly Ellipse _valueIndicatorContainer;
    private readonly MaterialLabel _valueIndicatorText;

    #endregion Layout

    #region Bindable Properties

    #region Label

    /// <summary>
    /// The backing store for the <see cref="Label">Label</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(nameof(Label), typeof(string), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="LabelColor">LabelColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelColorProperty = BindableProperty.Create(nameof(LabelColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialSlider), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="FontAttributes">FontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialSlider), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="LabelTransform">LabelTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelTransformProperty = BindableProperty.Create(nameof(LabelTransform), typeof(TextTransform), typeof(MaterialSlider), defaultValue: TextTransform.Default);

    #endregion Label

    #region Minimum

    /// <summary>
    /// The backing store for the <see cref="MinimumLabel">MinimumLabel</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumLabelProperty = BindableProperty.Create(nameof(MinimumLabel), typeof(string), typeof(MaterialSlider), defaultValue: null, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialSlider self)
        {
            self.SetMinimumPropertiesIsVisible();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="MinimumLabelColor">MinimumLabelColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumLabelColorProperty = BindableProperty.Create(nameof(MinimumLabelColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="MinimumFontFamily">MinimumFontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumFontFamilyProperty = BindableProperty.Create(nameof(MinimumFontFamily), typeof(string), typeof(MaterialSlider), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="MinimumCharacterSpacing">MinimumCharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumCharacterSpacingProperty = BindableProperty.Create(nameof(MinimumCharacterSpacing), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="MinimumFontAttributes">MinimumFontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumFontAttributesProperty = BindableProperty.Create(nameof(MinimumFontAttributes), typeof(FontAttributes), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="MinimumFontAutoScalingEnabled">MinimumFontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumFontAutoScalingEnabledProperty = BindableProperty.Create(nameof(MinimumFontAutoScalingEnabled), typeof(bool), typeof(MaterialSlider), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="MinimumFontSize">MinimumFontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumFontSizeProperty = BindableProperty.Create(nameof(MinimumFontSize), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="MinimumLabelTransform">MinimumLabelTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumLabelTransformProperty = BindableProperty.Create(nameof(MinimumLabelTransform), typeof(TextTransform), typeof(MaterialSlider), defaultValue: TextTransform.Default);

    /// <summary>
    /// The backing store for the <see cref="MinimumImageSource">MinimumImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumImageSourceProperty = BindableProperty.Create(nameof(MinimumImageSource), typeof(ImageSource), typeof(MaterialSlider), defaultValue: null, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialSlider self)
        {
            self.SetMinimumPropertiesIsVisible();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Minimum">Minimum</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(nameof(Minimum), typeof(double), typeof(MaterialSlider), defaultValue: 0.0);

    /// <summary>
    /// The backing store for the <see cref="ActiveTrackColor">ActiveTrackColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ActiveTrackColorProperty = BindableProperty.Create(nameof(ActiveTrackColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultActiveTrackColor);

    #endregion Minimum

    #region Maximum

    /// <summary>
    /// The backing store for the <see cref="MaximumLabel">MaximumLabel</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumLabelProperty = BindableProperty.Create(nameof(MaximumLabel), typeof(string), typeof(MaterialSlider), defaultValue: null, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialSlider self)
        {
            self.SetMaximumPropertiesIsVisible();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="MaximumLabelColor">MaximumLabelColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumLabelColorProperty = BindableProperty.Create(nameof(MaximumLabelColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="MaximumFontFamily">MaximumFontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumFontFamilyProperty = BindableProperty.Create(nameof(MaximumFontFamily), typeof(string), typeof(MaterialSlider), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="MaximumCharacterSpacing">MaximumCharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumCharacterSpacingProperty = BindableProperty.Create(nameof(MaximumCharacterSpacing), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="MaximumFontAttributes">MaximumFontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumFontAttributesProperty = BindableProperty.Create(nameof(MaximumFontAttributes), typeof(FontAttributes), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="MaximumFontAutoScalingEnabled">MaximumFontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumFontAutoScalingEnabledProperty = BindableProperty.Create(nameof(MaximumFontAutoScalingEnabled), typeof(bool), typeof(MaterialSlider), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="MaximumFontSize">MaximumFontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumFontSizeProperty = BindableProperty.Create(nameof(MaximumFontSize), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="MaximumLabelTransform">MaximumLabelTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumLabelTransformProperty = BindableProperty.Create(nameof(MaximumLabelTransform), typeof(TextTransform), typeof(MaterialSlider), defaultValue: TextTransform.Default);

    /// <summary>
    /// The backing store for the <see cref="MaximumImageSource">MaximumImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumImageSourceProperty = BindableProperty.Create(nameof(MaximumImageSource), typeof(ImageSource), typeof(MaterialSlider), defaultValue: null, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialSlider self)
        {
            self.SetMaximumPropertiesIsVisible();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Maximum">Maximum</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(nameof(Maximum), typeof(double), typeof(MaterialSlider), defaultValue: 1.0);

    /// <summary>
    /// The backing store for the <see cref="InactiveTrackColor">InactiveTrackColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty InactiveTrackColorProperty = BindableProperty.Create(nameof(InactiveTrackColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultInactiveTrackColor);

    #endregion Maximum

    #region Track

    /// <summary>
    /// The backing store for the <see cref="TrackHeight">TrackHeight</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrackHeightProperty =  BindableProperty.Create(nameof(TrackHeight), typeof(int), typeof(MaterialSlider), defaultValue: 16);

    /// <summary>
    /// The backing store for the <see cref="TrackCornerRadius">TrackCornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrackCornerRadiusProperty = BindableProperty.Create(nameof(TrackCornerRadius), typeof(int), typeof(MaterialSlider), defaultValue: 10);

    /// <summary>
    /// The backing store for the <see cref="TrackImageSource">TrackImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrackImageSourceProperty = BindableProperty.Create(nameof(TrackImageSource), typeof(ImageSource), typeof(MaterialSlider), defaultValue: null, propertyChanged: (bindableObject, _, _) => 
    { 
        if (bindableObject is MaterialSlider self)
        {
            self.SetBackgroundImage();
        }
    });

    #endregion Track

    #region Thumb

    /// <summary>
    /// The backing store for the <see cref="ThumbColor">ThumbColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbColorProperty = BindableProperty.Create(nameof(ThumbColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultThumbColor);

    /// <summary>
    /// The backing store for the <see cref="ThumbImageSource">ThumbImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbImageSourceProperty = BindableProperty.Create(nameof(ThumbImageSource), typeof(ImageSource), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialSlider), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="ThumbWidth">ThumbWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbWidthProperty = BindableProperty.Create(nameof(ThumbWidth), typeof(int), typeof(MaterialSlider), defaultValue: DefaultThumbWidth);

    /// <summary>
    /// The backing store for the <see cref="ThumbHeight">ThumbHeight</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ThumbHeightProperty = BindableProperty.Create(nameof(ThumbHeight), typeof(int), typeof(MaterialSlider), defaultValue: DefaultThumbHeight);

    #endregion Thumb

    #region ValueIndicator

    /// <summary>
    /// The backing store for the <see cref="ValueIndicatorBackgroundColor">ValueIndicatorBackgroundColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueIndicatorBackgroundColorProperty = BindableProperty.Create(nameof(ValueIndicatorBackgroundColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultValueIndicatorBackgroundColor, propertyChanged: (bindableObject, _, newValue) =>
    {
        if (bindableObject is MaterialSlider self && newValue is Color newBackgorundColor)
        {
            self._valueIndicatorContainer.Fill = new SolidColorBrush(newBackgorundColor);
            self._valueIndicatorContainer.Stroke = new SolidColorBrush(newBackgorundColor);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="ValueIndicatorSize">ValueIndicatorSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueIndicatorSizeProperty = BindableProperty.Create(nameof(ValueIndicatorSize), typeof(int), typeof(MaterialSlider), defaultValue: DefaultValueIndicatorSize);

    /// <summary>
    /// The backing store for the <see cref="ShowValueIndicator">ShowValueIndicator</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ShowValueIndicatorProperty = BindableProperty.Create(nameof(ShowValueIndicator), typeof(bool), typeof(MaterialSlider), defaultValue: true, propertyChanged: (bindableObject, _, newValue) => 
    {
        if(bindableObject is MaterialSlider self && newValue is bool value)
        {
            self.Padding = value ? new Thickness(0, self.ValueIndicatorSize / 1.5, 0, 10) : new Thickness(0);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="ValueIndicatorTextColor">ValueIndicatorTextColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueIndicatorTextColorProperty = BindableProperty.Create(nameof(ValueIndicatorTextColor), typeof(Color), typeof(MaterialSlider), defaultValueCreator: DefaultValueIndicatorTextColor);

    /// <summary>
    /// The backing store for the <see cref="ValueIndicatorFontSize">ValueIndicatorFontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueIndicatorFontSizeProperty = BindableProperty.Create(nameof(ValueIndicatorFontSize), typeof(double), typeof(MaterialSlider), defaultValueCreator: DefaultValueIndicatorFontSize);

    /// <summary>
    /// The backing store for the <see cref="ValueIndicatorFormat">ValueIndicatorFormat</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueIndicatorFormatProperty = BindableProperty.Create(nameof(ValueIndicatorFormat), typeof(string), typeof(MaterialSlider), defaultValue: DefaultValueIndicatorFormat);

    #endregion ValueIndicator

    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(MaterialSlider), defaultValue: true, defaultBindingMode: BindingMode.TwoWay, propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialSlider self && newValue is bool)
        {
            self.ChangeVisualState();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="UserInteractionEnabled">UserInteractionEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty UserInteractionEnabledProperty = BindableProperty.Create(nameof(UserInteractionEnabled), typeof(bool), typeof(MaterialSlider), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="ShowIcons">ShowIcons</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ShowIconsProperty = BindableProperty.Create(nameof(ShowIcons), typeof(bool), typeof(MaterialSlider), defaultValue: false, propertyChanged: (bindable, _, _) => 
    { 
        if (bindable is MaterialSlider self)
        {
            self.SetMinimumPropertiesIsVisible();
            self.SetMaximumPropertiesIsVisible();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Value">Value</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(nameof(Value), typeof(double), typeof(MaterialSlider), defaultBindingMode: BindingMode.TwoWay, defaultValue: 0.0);

    /// <summary>
    /// The backing store for the <see cref="DragStartedCommand">DragStartedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty DragStartedCommandProperty = BindableProperty.Create(nameof(DragStartedCommand), typeof(ICommand), typeof(MaterialSlider));

    /// <summary>
    /// The backing store for the <see cref="DragCompletedCommand">DragCompletedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty DragCompletedCommandProperty = BindableProperty.Create(nameof(DragCompletedCommand), typeof(ICommand), typeof(MaterialSlider));

    /// <summary>
    /// The backing store for the <see cref="ValueChangedCommand">ValueChangedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueChangedCommandProperty = BindableProperty.Create(nameof(ValueChangedCommand), typeof(ICommand), typeof(MaterialSlider));

    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialSlider), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="Slider">Slider</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public Slider InternalSlider => _slider;

    #region Label

    /// <summary>
    /// Gets or sets the text for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the text of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
    /// </default>
    public Color LabelColor
    {
        get => (Color)GetValue(LabelColorProperty);
        set => SetValue(LabelColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string FontFamily
    {
        get => (string)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing between characters of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontTracking.BodyMedium">MaterialFontTracking.BodyMedium</see>
    /// </default>
    public double CharacterSpacing
    {
        get => (double)GetValue(CharacterSpacingProperty);
        set => SetValue(CharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that indicates whether the font of the label is bold, italic, or neither.
    /// This is a bindable property.
    /// </summary>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributesProperty);
        set => SetValue(FontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the label reflects the text scaling preferences set in the operating system.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    /// <remarks>Typically this should always be enabled for accessibility reasons.</remarks>
    public bool FontAutoScalingEnabled
    {
        get => (bool)GetValue(FontAutoScalingEnabledProperty);
        set => SetValue(FontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>
    /// </default>
    [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the casing of the <see cref="Label">label</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextTransform.Default">TextTransform.Default</see>
    /// </default>
    public TextTransform LabelTransform
    {
        get => (TextTransform)GetValue(LabelTransformProperty);
        set => SetValue(LabelTransformProperty, value);
    }

    #endregion Label

    #region Minimum

    /// <summary>
    /// Gets or sets the text for the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public string MinimumLabel
    {
        get => (string)GetValue(MinimumLabelProperty);
        set => SetValue(MinimumLabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the text of the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
    /// </default>
    public Color MinimumLabelColor
    {
        get => (Color)GetValue(MinimumLabelColorProperty);
        set => SetValue(MinimumLabelColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string MinimumFontFamily
    {
        get => (string)GetValue(MinimumFontFamilyProperty);
        set => SetValue(MinimumFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing between characters of the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontTracking.BodyMedium">MaterialFontTracking.BodyMedium</see>
    /// </default>
    public double MinimumCharacterSpacing
    {
        get => (double)GetValue(MinimumCharacterSpacingProperty);
        set => SetValue(MinimumCharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that indicates whether the font of the minimum label is bold, italic, or neither.
    /// This is a bindable property.
    /// </summary>
    public FontAttributes MinimumFontAttributes
    {
        get => (FontAttributes)GetValue(MinimumFontAttributesProperty);
        set => SetValue(MinimumFontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the minimum label reflects the text scaling preferences set in the operating system.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    /// <remarks>Typically this should always be enabled for accessibility reasons.</remarks>
    public bool MinimumFontAutoScalingEnabled
    {
        get => (bool)GetValue(MinimumFontAutoScalingEnabledProperty);
        set => SetValue(MinimumFontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>
    /// </default>
    public double MinimumFontSize
    {
        get => (double)GetValue(MinimumFontSizeProperty);
        set => SetValue(MinimumFontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the casing of the minimum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextTransform.Default">TextTransform.Default</see>
    /// </default>
    public TextTransform MinimumLabelTransform
    {
        get => (TextTransform)GetValue(MinimumLabelTransformProperty);
        set => SetValue(MinimumLabelTransformProperty, value);
    }

    /// <summary>
    /// Gets or sets the image displayed on the minimum side.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>The image is shown, instead of <see cref="MinimumLabel">MinimumLabel</see>, only when <see cref="ShowIcons">ShowIcons</see> is <see langword="true"/>.</remarks>
    public ImageSource MinimumImageSource
    {
        get => (ImageSource)GetValue(MinimumImageSourceProperty);
        set => SetValue(MinimumImageSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the minimum value of the slider.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the active track.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color ActiveTrackColor
    {
        get => (Color)GetValue(ActiveTrackColorProperty);
        set => SetValue(ActiveTrackColorProperty, value);
    }

    #endregion Minimum

    #region Maximum

    /// <summary>
    /// Gets or sets the text for the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public string MaximumLabel
    {
        get => (string)GetValue(MaximumLabelProperty);
        set => SetValue(MaximumLabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the text of the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
    /// </default>
    public Color MaximumLabelColor
    {
        get => (Color)GetValue(MaximumLabelColorProperty);
        set => SetValue(MaximumLabelColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string MaximumFontFamily
    {
        get => (string)GetValue(MaximumFontFamilyProperty);
        set => SetValue(MaximumFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing between characters of the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontTracking.BodyMedium">MaterialFontTracking.BodyMedium</see>
    /// </default>
    public double MaximumCharacterSpacing
    {
        get => (double)GetValue(MaximumCharacterSpacingProperty);
        set => SetValue(MaximumCharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that indicates whether the font of the maximum label is bold, italic, or neither.
    /// This is a bindable property.
    /// </summary>
    public FontAttributes MaximumFontAttributes
    {
        get => (FontAttributes)GetValue(MaximumFontAttributesProperty);
        set => SetValue(MaximumFontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the maximum label reflects the text scaling preferences set in the operating system.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    /// <remarks>Typically this should always be enabled for accessibility reasons.</remarks>
    public bool MaximumFontAutoScalingEnabled
    {
        get => (bool)GetValue(MaximumFontAutoScalingEnabledProperty);
        set => SetValue(MaximumFontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>
    /// </default>
    public double MaximumFontSize
    {
        get => (double)GetValue(MaximumFontSizeProperty);
        set => SetValue(MaximumFontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the casing of the maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextTransform.Default">TextTransform.Default</see>
    /// </default>
    public TextTransform MaximumLabelTransform
    {
        get => (TextTransform)GetValue(MaximumLabelTransformProperty);
        set => SetValue(MaximumLabelTransformProperty, value);
    }

    /// <summary>
    /// Gets or sets the image displayed on the maximum side.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>The image is shown, instead of <see cref="MaximumLabel">MaximumLabel</see>, only when <see cref="ShowIcons">ShowIcons</see> is <see langword="true"/>.</remarks>
    public ImageSource MaximumImageSource
    {
        get => (ImageSource)GetValue(MaximumImageSourceProperty);
        set => SetValue(MaximumImageSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum value of the slider.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 1
    /// </default>
    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the inactive track.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.SecondaryContainer">MaterialLightTheme.SecondaryContainer</see> - Dark: <see cref="MaterialDarkTheme.SecondaryContainer">MaterialDarkTheme.SecondaryContainer</see>
    /// </default>
    public Color InactiveTrackColor
    {
        get => (Color)GetValue(InactiveTrackColorProperty);
        set => SetValue(InactiveTrackColorProperty, value);
    }

    #endregion Maximum

    #region Track

    /// <summary>
    /// Gets or sets the track height for the slider control.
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
    /// Gets or sets the track corner radius for the slider control.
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
    /// Gets or sets an <see cref="ImageSource">image</see> displayed as the track of the slider control.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>Setting this property makes <see cref="ActiveTrackColor">ActiveTrackColor</see> and <see cref="InactiveTrackColor">InactiveTrackColor</see> transparent.</remarks>
    public ImageSource TrackImageSource
    {
        get => (ImageSource)GetValue(TrackImageSourceProperty);
        set => SetValue(TrackImageSourceProperty, value);
    }

    #endregion Track

    #region Thumb

    /// <summary>
    /// Gets or sets the thumb <see cref="Color">color</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color ThumbColor
    {
        get => (Color)GetValue(ThumbColorProperty);
        set => SetValue(ThumbColorProperty, value);
    }

    /// <summary>
    /// Gets or sets an <see cref="ImageSource">image</see> displayed as the thumb.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>On iOS, it's recommended to also set <see cref="BackgroundColor">BackgroundColor</see>, which is drawn behind the thumb image.</remarks>
    public ImageSource ThumbImageSource
    {
        get => (ImageSource)GetValue(ThumbImageSourceProperty);
        set => SetValue(ThumbImageSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the color drawn around the thumb (the thumb shadow).
    /// Set it to the background color of the slider's container for a proper design.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public new Color BackgroundColor
    {
        get => (Color)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the thumb width.
    /// This is a bindable property.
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
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 44
    /// </default>
    public int ThumbHeight
    {
        get => (int)GetValue(ThumbHeightProperty);
        set => SetValue(ThumbHeightProperty, value);
    }

    #endregion Thumb

    #region ValueIndicator

    /// <summary>
    /// Gets or sets the background color of the value indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseSurface">MaterialLightTheme.InverseSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseSurface">MaterialDarkTheme.InverseSurface</see>
    /// </default>
    public Color ValueIndicatorBackgroundColor
    {
        get => (Color)GetValue(ValueIndicatorBackgroundColorProperty);
        set => SetValue(ValueIndicatorBackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the value indicator size.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 44
    /// </default>
    public int ValueIndicatorSize
    {
        get => (int)GetValue(ValueIndicatorSizeProperty);
        set => SetValue(ValueIndicatorSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the value indicator is shown while the thumb is dragged.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    public bool ShowValueIndicator
    {
        get => (bool)GetValue(ShowValueIndicatorProperty);
        set => SetValue(ShowValueIndicatorProperty, value);
    }

    /// <summary>
    /// Gets or sets the text color of the value indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseOnSurface">MaterialLightTheme.InverseOnSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseOnSurface">MaterialDarkTheme.InverseOnSurface</see>
    /// </default>
    public Color ValueIndicatorTextColor
    {
        get => (Color)GetValue(ValueIndicatorTextColorProperty);
        set => SetValue(ValueIndicatorTextColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the value indicator text.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see>
    /// </default>
    public double ValueIndicatorFontSize
    {
        get => (double)GetValue(ValueIndicatorFontSizeProperty);
        set => SetValue(ValueIndicatorFontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the format of the value indicator text. The value is formatted with <see cref="string.Format(string, object)">string.Format</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// {0:0.00}
    /// </default>
    public string ValueIndicatorFormat
    {
        get => (string)GetValue(ValueIndicatorFormatProperty);
        set => SetValue(ValueIndicatorFormatProperty, value);
    }

    #endregion ValueIndicator

    /// <summary>
    /// Gets or sets whether <see cref="MinimumImageSource">MinimumImageSource</see> and <see cref="MaximumImageSource">MaximumImageSource</see> are shown.
    /// When an image is shown, it replaces the minimum or maximum label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="false"/>
    /// </default>
    public bool ShowIcons
    {
        get => (bool)GetValue(ShowIconsProperty);
        set => SetValue(ShowIconsProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the user can interact with the slider.
    /// Unlike <see cref="IsEnabled">IsEnabled</see>, it doesn't change the visual state of the control.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    public bool UserInteractionEnabled
    {
        get => (bool)GetValue(UserInteractionEnabledProperty);
        set => SetValue(UserInteractionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the slider is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    public new bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the value of the slider.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the command executed at the beginning of a drag action.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ICommand DragStartedCommand
    {
        get => (ICommand)GetValue(DragStartedCommandProperty);
        set => SetValue(DragStartedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the command executed at the end of a drag action.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ICommand DragCompletedCommand
    {
        get => (ICommand)GetValue(DragCompletedCommandProperty);
        set => SetValue(DragCompletedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the command executed when <see cref="Value">Value</see> changes.
    /// The command parameter is the <see cref="ValueChangedEventArgs">ValueChangedEventArgs</see> of the change.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ICommand ValueChangedCommand
    {
        get => (ICommand)GetValue(ValueChangedCommandProperty);
        set => SetValue(ValueChangedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    /// 
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The <see cref="Slider">Slider</see> control uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The label uses the identifier "{AutomationId}_Label".
    /// 
    /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
    /// </remarks>
    public new string AutomationId
    {
        get => (string)GetValue(AutomationIdProperty);
        set => SetValue(AutomationIdProperty, value);
    }

    #endregion Properties

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialSlider">MaterialSlider</see> class.
    /// </summary>
    public MaterialSlider()
    {
        this.SetAppTheme(LabelColorProperty, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Dark);
        this.SetAppTheme(MinimumLabelColorProperty, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Dark);
        this.SetAppTheme(MaximumLabelColorProperty, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Dark);
        
        Padding = ShowValueIndicator ? new Thickness(0, ValueIndicatorSize / 1.5, 0, 10) : new Thickness(0);

        Grid mainLayout = new()
        {
            IsClippedToBounds = true,
            Margin = new Thickness(0, 0),
            VerticalOptions = LayoutOptions.Fill,
            HorizontalOptions = LayoutOptions.Fill,
            RowDefinitions = new()
            {
                new()
                {
                    Height =  GridLength.Auto
                },
                new()
                {
                    Height = GridLength.Star
                }
            },
            ColumnDefinitions = new()
            {
                new()
                {
                    Width = GridLength.Star
                }
            }
        };

        MaterialLabel label = new()
        {
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
            Margin = new Thickness(16, 0, 16, 4)
        };
        label.SetValue(Grid.RowProperty, 0);

        label.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(Label), source: this));
        label.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(LabelColor), source: this));
        label.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        label.SetBinding(MaterialLabel.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        label.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        label.SetBinding(MaterialLabel.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        label.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        label.SetBinding(MaterialLabel.TextTransformProperty, new Binding(nameof(LabelTransform), source: this));
        label.SetBinding(MaterialLabel.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        label.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "Label"));

        mainLayout.Children.Add(label);

        Grid containerLayout = new()
        {
            Margin = new Thickness(0, 5, 0, 0),
            Padding = new Thickness(0),
            HorizontalOptions = LayoutOptions.Fill,
            RowDefinitions = new()
            {
                new()
                {
                    Height =  GridLength.Star
                }
            },
            ColumnDefinitions = new()
            {
                new()
                {
                    Width = GridLength.Auto
                },
                new()
                {
                    Width = GridLength.Star
                },
                new()
                {
                    Width = GridLength.Auto
                }
            },
            VerticalOptions = LayoutOptions.Fill
        };

        containerLayout.SetValue(Grid.RowProperty, 1);

        _backgroundImage = new()
        {
            IsVisible = false,
            Aspect = Aspect.AspectFit,
            Margin = new Thickness(10, 0)
        };

        _backgroundImage.SetValue(Grid.RowProperty, 0);
        _backgroundImage.SetValue(Grid.ColumnProperty, 1);

        containerLayout.Children.Add(_backgroundImage);
        _backgroundImage.SetBinding(Image.SourceProperty, new Binding(nameof(TrackImageSource), source: this));

        _minimumLabel = new()
        {
            IsVisible = false,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Margin = new Thickness(0, 0, 5, 0)
        };

        _minimumLabel.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(MinimumLabel), source: this));
        _minimumLabel.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(MinimumLabelColor), source: this));
        _minimumLabel.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(MinimumFontFamily), source: this));
        _minimumLabel.SetBinding(MaterialLabel.CharacterSpacingProperty, new Binding(nameof(MinimumCharacterSpacing), source: this));
        _minimumLabel.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(MinimumFontAttributes), source: this));
        _minimumLabel.SetBinding(MaterialLabel.FontAutoScalingEnabledProperty, new Binding(nameof(MinimumFontAutoScalingEnabled), source: this));
        _minimumLabel.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(MinimumFontSize), source: this));
        _minimumLabel.SetBinding(MaterialLabel.TextTransformProperty, new Binding(nameof(MinimumLabelTransform), source: this));
        _minimumLabel.SetBinding(MaterialLabel.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _minimumLabel.SetValue(Grid.RowProperty, 0);
        _minimumLabel.SetValue(Grid.ColumnProperty, 0);

        containerLayout.Children.Add(_minimumLabel);

        _minimumImage = new()
        {
            IsVisible = false,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Center,
            WidthRequest = 24,
            HeightRequest = 24,
            Margin = new Thickness(0, 0, 5, 0)
        };
        _minimumImage.SetBinding(Image.SourceProperty, new Binding(nameof(MinimumImageSource), source: this));

        _minimumImage.SetValue(Grid.RowProperty, 0);
        _minimumImage.SetValue(Grid.ColumnProperty, 0);

        containerLayout.Children.Add(_minimumImage);

        _slider = new()
        {
            HorizontalOptions = LayoutOptions.Fill,
            VerticalOptions = LayoutOptions.Center,
        };

        _slider.On<iOS>().SetUpdateOnTap(true);

        _slider.SetBinding(Slider.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _slider.SetBinding(Slider.MinimumProperty, new Binding(nameof(Minimum), source: this));
        _slider.SetBinding(Slider.MaximumProperty, new Binding(nameof(Maximum), source: this));
        _slider.SetBinding(Slider.ValueProperty, new Binding(nameof(Value), source: this));
        _slider.SetBinding(Slider.MinimumTrackColorProperty, new Binding(nameof(ActiveTrackColor), source: this));
        _slider.SetBinding(Slider.MaximumTrackColorProperty, new Binding(nameof(InactiveTrackColor), source: this));
        _slider.SetBinding(Slider.ThumbColorProperty, new Binding(nameof(ThumbColor), source: this));
        _slider.SetBinding(Slider.ThumbImageSourceProperty, new Binding(nameof(ThumbImageSource), source: this));
        _slider.SetBinding(Slider.DragCompletedCommandProperty, new Binding(nameof(DragCompletedCommand), source: this));
        _slider.SetBinding(Slider.DragStartedCommandProperty, new Binding(nameof(DragStartedCommand), source: this));
        _slider.SetBinding(CustomSlider.TrackHeightProperty, new Binding(nameof(TrackHeight), source: this));
        _slider.SetBinding(CustomSlider.TrackCornerRadiusProperty, new Binding(nameof(TrackCornerRadius), source: this));
        _slider.SetBinding(CustomSlider.UserInteractionEnabledProperty, new Binding(nameof(UserInteractionEnabled), source: this));
        _slider.SetBinding(CustomSlider.ThumbBackgroundColorProperty, new Binding(nameof(BackgroundColor), source: this));
        _slider.SetBinding(CustomSlider.ThumbWidthProperty, new Binding(nameof(ThumbWidth), source: this));
        _slider.SetBinding(CustomSlider.ThumbHeightProperty, new Binding(nameof(ThumbHeight), source: this));
        _slider.SetBinding(Slider.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        _slider.SetValue(Grid.RowProperty, 0);
        _slider.SetValue(Grid.ColumnProperty, 1);

        _slider.DragCompleted += OnDragCompleted;
        _slider.DragStarted += OnDragStarted;
        _slider.ValueChanged += OnValueChanged;

        containerLayout.Children.Add(_slider);

        _maximumLabel = new()
        {
            IsVisible = false,
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Margin = new Thickness(5, 0, 0, 0)
        };

        _maximumLabel.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(MaximumLabel), source: this));
        _maximumLabel.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(MaximumLabelColor), source: this));
        _maximumLabel.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(MaximumFontFamily), source: this));
        _maximumLabel.SetBinding(MaterialLabel.CharacterSpacingProperty, new Binding(nameof(MaximumCharacterSpacing), source: this));
        _maximumLabel.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(MaximumFontAttributes), source: this));
        _maximumLabel.SetBinding(MaterialLabel.FontAutoScalingEnabledProperty, new Binding(nameof(MaximumFontAutoScalingEnabled), source: this));
        _maximumLabel.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(MaximumFontSize), source: this));
        _maximumLabel.SetBinding(MaterialLabel.TextTransformProperty, new Binding(nameof(MaximumLabelTransform), source: this));
        _maximumLabel.SetBinding(MaterialLabel.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));

        _maximumLabel.SetValue(Grid.RowProperty, 0);
        _maximumLabel.SetValue(Grid.ColumnProperty, 2);

        containerLayout.Children.Add(_maximumLabel);

        _maximumImage = new()
        {
            IsVisible = false,
            Aspect = Aspect.AspectFit,
            HorizontalOptions = LayoutOptions.End,
            VerticalOptions = LayoutOptions.Center,
            WidthRequest = 24,
            HeightRequest = 24,
            Margin = new Thickness(5, 0, 0, 0)
        };
        _maximumImage.SetBinding(Image.SourceProperty, new Binding(nameof(MaximumImageSource), source: this));

        _maximumImage.SetValue(Grid.RowProperty, 0);
        _maximumImage.SetValue(Grid.ColumnProperty, 2);

        containerLayout.Children.Add(_maximumImage);

        _valueIndicatorContainer = new Ellipse
        {
            StrokeThickness = 2,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            IsVisible = false,
        };
        _valueIndicatorContainer.SetValue(Grid.RowSpanProperty, 2);

        _valueIndicatorContainer.SetBinding(Ellipse.WidthRequestProperty, new Binding(nameof(ValueIndicatorSize), source: this));
        _valueIndicatorContainer.SetBinding(Ellipse.HeightRequestProperty, new Binding(nameof(ValueIndicatorSize), source: this));
        _valueIndicatorContainer.SetBinding(Ellipse.FillProperty, new Binding(nameof(ValueIndicatorBackgroundColor), source: this));
        _valueIndicatorContainer.SetBinding(Ellipse.StrokeProperty, new Binding(nameof(ValueIndicatorBackgroundColor), source: this));

        _valueIndicatorText = new MaterialLabel
        {
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            IsVisible = false,
            MaxLines = 1,
        };
        _valueIndicatorText.SetValue(Grid.RowSpanProperty, 2);

        _valueIndicatorText.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(ValueIndicatorTextColor), source: this));
        _valueIndicatorText.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(ValueIndicatorFontSize), source: this));

        mainLayout.Children.Add(containerLayout);
        mainLayout.Children.Add(_valueIndicatorContainer);
        mainLayout.Children.Add(_valueIndicatorText);

        Content = mainLayout;
        mainLayout.IsClippedToBounds = false;
    }

    #endregion Constructors

    #region Events

    /// <summary>
    /// Occurs when <see cref="Value">Value</see> changes, before <see cref="ValueChangedCommand">ValueChangedCommand</see> runs.
    /// </summary>
    public event EventHandler<ValueChangedEventArgs>? ValueChanged;

    /// <summary>
    /// Occurs at the end of a drag action.
    /// </summary>
    public event EventHandler? DragCompleted;

    /// <summary>
    /// Occurs at the beginning of a drag action.
    /// </summary>
    public event EventHandler? DragStarted;

    #endregion Events

    #region Methods

    private void SetMinimumPropertiesIsVisible()
    {
        _minimumImageIsVisible = ShowIcons && MinimumImageSource is not null;
        _minimumLabelIsVisible = !string.IsNullOrEmpty(MinimumLabel) && (!ShowIcons || !_minimumImageIsVisible);
        _minimumLabel.IsVisible = _minimumLabelIsVisible;
        _minimumImage.IsVisible = _minimumImageIsVisible;
    }

    private void SetMaximumPropertiesIsVisible()
    {
        _maximumImageIsVisible = ShowIcons && MaximumImageSource is not null;
        _maximumLabelIsVisible = !string.IsNullOrEmpty(MaximumLabel) && (!ShowIcons || !_maximumImageIsVisible);
        _maximumLabel.IsVisible = _maximumLabelIsVisible;
        _maximumImage.IsVisible = _maximumImageIsVisible;
    }

    private void OnDragStarted(object? sender, EventArgs e)
    {
        _isDragging = true;
        DragStarted?.Invoke(sender, e);
    }

    private void OnDragCompleted(object? sender, EventArgs e)
    {
        _valueIndicatorContainer.IsVisible = false;
        _valueIndicatorText.IsVisible = false;
        _isDragging = false;
        DragCompleted?.Invoke(sender, e);
    }

    private void OnValueChanged(object? sender, ValueChangedEventArgs e)
    {
        this.Value = e.NewValue;
        UpdateThumbLabelPosition();

        ValueChanged?.Invoke(sender, e);
        if (ValueChangedCommand?.CanExecute(e) ?? false)
        {
            ValueChangedCommand.Execute(e);
        }
    }

    private void SetBackgroundImage()
    {
        this.ActiveTrackColor = Colors.Transparent;
        this.InactiveTrackColor = Colors.Transparent;
        _backgroundImage.IsVisible = TrackImageSource is not null;
    }

    private void UpdateThumbLabelPosition()
    {
        if (_isDragging && ShowValueIndicator)
        {
            _valueIndicatorContainer.IsVisible = true;
            _valueIndicatorText.IsVisible = true;

            double thumbX = (_slider.Value - _slider.Minimum) / (_slider.Maximum - _slider.Minimum) * (_slider.Width - _valueIndicatorContainer.Width);
            _valueIndicatorContainer.TranslationX = thumbX - _slider.Width / 2 + _valueIndicatorContainer.Width / 2;
            _valueIndicatorText.TranslationX = thumbX - _slider.Width / 2 + _valueIndicatorContainer.Width / 2;

            _valueIndicatorText.Text = string.Format(ValueIndicatorFormat, _slider.Value);

#if IOS || MACCATALYST
            _valueIndicatorContainer.TranslationY = ThumbHeight * -0.8;
            _valueIndicatorText.TranslationY = ThumbHeight * -0.8;
#else
            _valueIndicatorContainer.TranslationY = ThumbHeight / -1.5;
            _valueIndicatorText.TranslationY = ThumbHeight / -1.5;
#endif
        }
    }

    /// <inheritdoc />
    protected override void ChangeVisualState()
    {
        if (!IsEnabled)
        {
            VisualStateManager.GoToState(this, SliderCommonStates.Disabled);
        }
        else if (_isDragging)
        {
            VisualStateManager.GoToState(this, SliderCommonStates.Pressed);
        }
        else
        {
            VisualStateManager.GoToState(this, SliderCommonStates.Normal);
        }
    }

    #endregion Methods

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialSliderStyles();
        return resourceDictionary.Values.OfType<Style>();
    }
    #endregion Styles
}

class SliderCommonStates : VisualStateManager.CommonStates
{
    public const string Pressed = "Pressed";
}
