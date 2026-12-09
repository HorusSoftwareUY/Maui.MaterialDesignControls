using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Animations;
using Microsoft.Maui.Controls.Shapes;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines the visual type of a Material input control.
/// </summary>
public enum MaterialInputType
{
    /// <summary>Filled input type.</summary>
    Filled,
    /// <summary>Outlined input type.</summary>
    Outlined
}

/// <summary>
/// Defines the combinations of <see cref="MaterialInputType">MaterialInputType</see> and visual state used to style Material input controls.
/// </summary>
public enum MaterialInputTypeStates
{
    /// <summary>Filled disabled state.</summary>
    FilledDisabled,
    /// <summary>Filled focused state.</summary>
    FilledFocused,
    /// <summary>Filled normal state.</summary>
    FilledNormal,
    /// <summary>Filled with error state.</summary>
    FilledError,
    /// <summary>Filled focused with error state.</summary>
    FilledErrorFocused,
    /// <summary>Outlined disabled state.</summary>
    OutlinedDisabled,
    /// <summary>Outlined focused state.</summary>
    OutlinedFocused,
    /// <summary>Outlined normal state.</summary>
    OutlinedNormal,
    /// <summary>Outlined with error state.</summary>
    OutlinedError,
    /// <summary>Outlined focused with error state.</summary>
    OutlinedErrorFocused
}

/// <summary>
/// Base class for the Material input controls: text field, multiline text field, picker, date picker and time picker.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public abstract partial class MaterialInputBase : IValidableView
{
    #region Attributes

    /// <summary>
    /// Default value of <see cref="Type">Type</see>.
    /// </summary>
    protected const MaterialInputType DefaultInputType = MaterialInputType.Filled;
    /// <summary>
    /// Default value of <see cref="IsEnabled">IsEnabled</see>.
    /// </summary>
    protected const bool DefaultIsEnabled = true;
    /// <summary>
    /// Default value of <see cref="TextColor">TextColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurface color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurface, Dark = MaterialDarkTheme.OnSurface }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="LeadingIconTintColor">LeadingIconTintColor</see> and <see cref="TrailingIconTintColor">TrailingIconTintColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurfaceVariant color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultIconTintColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="Background">Background</see>.
    /// </summary>
    /// <remarks>
    /// The default background of an <see cref="Entry">Entry</see>. While the property keeps this value, the input applies the Material value for its type and state.
    /// </remarks>
    protected static readonly Brush? DefaultBackground = Entry.BackgroundProperty.DefaultValue as Brush;
    /// <summary>
    /// Default value of <see cref="BorderWidth">BorderWidth</see>.
    /// </summary>
    /// <remarks>
    /// While the property keeps this value, the input applies the Material value for its type and state.
    /// </remarks>
    protected const double DefaultBorderWidth = 1;
    /// <summary>
    /// Default value of <see cref="BorderColor">BorderColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurfaceVariant color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultBorderColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="CornerRadius">CornerRadius</see>.
    /// </summary>
    /// <remarks>
    /// While the property keeps this value, the input applies the Material value for its type and state.
    /// </remarks>
    protected static readonly CornerRadius DefaultCornerRadius = new(0);
    /// <summary>
    /// Default value of <see cref="HorizontalTextAlignment">HorizontalTextAlignment</see>.
    /// </summary>
    protected const TextAlignment DefaultHorizontalTextAlignment = TextAlignment.Start;
    /// <summary>
    /// Default value of <see cref="FontFamily">FontFamily</see>, <see cref="PlaceholderFontFamily">PlaceholderFontFamily</see>, <see cref="LabelFontFamily">LabelFontFamily</see> and <see cref="SupportingFontFamily">SupportingFontFamily</see>.
    /// </summary>
    /// <remarks>
    /// Its value is <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
    /// <summary>
    /// Default value of <see cref="FontSize">FontSize</see> and <see cref="PlaceholderSize">PlaceholderSize</see>.
    /// </summary>
    /// <remarks>
    /// Its value is <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.BodyLarge;
    /// <summary>
    /// Default value of <see cref="PlaceholderColor">PlaceholderColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurfaceVariant color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultPlaceholderColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="LabelColor">LabelColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurfaceVariant color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultLabelColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="LabelSize">LabelSize</see>.
    /// </summary>
    /// <remarks>
    /// Its value is <see cref="MaterialFontSize.BodySmall">MaterialFontSize.BodySmall</see>.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultLabelSize = _ => MaterialFontSize.BodySmall;
    /// <summary>
    /// Default value of <see cref="LabelMargin">LabelMargin</see>.
    /// </summary>
    /// <remarks>
    /// Outlined inputs use a left margin aligned with the supporting text instead.
    /// </remarks>
    protected static readonly Thickness DefaultLabelMargin = new (0);
    /// <summary>
    /// Default value of <see cref="LabelPadding">LabelPadding</see>.
    /// </summary>
    protected static readonly Thickness DefaultLabelPadding = new (0);
    /// <summary>
    /// Default value of <see cref="SupportingColor">SupportingColor</see>.
    /// </summary>
    /// <remarks>
    /// The OnSurfaceVariant color of the current app theme.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultSupportingTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    /// <summary>
    /// Default value of <see cref="SupportingSize">SupportingSize</see>.
    /// </summary>
    /// <remarks>
    /// Its value is <see cref="MaterialFontSize.BodySmall">MaterialFontSize.BodySmall</see>.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultSupportingSize = _ => MaterialFontSize.BodySmall;
    /// <summary>
    /// Default value of <see cref="SupportingMargin">SupportingMargin</see>.
    /// </summary>
    protected static readonly Thickness DefaultSupportingMargin = new (16, 4);
    /// <summary>
    /// Default value of <see cref="HeightRequest">HeightRequest</see>.
    /// </summary>
    protected const double DefaultHeightRequest = 48.0;
    /// <summary>
    /// Default value of <see cref="AlwaysShowLabel">AlwaysShowLabel</see>.
    /// </summary>
    protected const bool DefaultAlwaysShowLabel = false;
    /// <summary>
    /// Default value of <see cref="ErrorIcon">ErrorIcon</see>.
    /// </summary>
    /// <remarks>
    /// Its value is <see cref="MaterialIcon.Error">MaterialIcon.Error</see>.
    /// </remarks>
    protected static readonly BindableProperty.CreateDefaultValueDelegate DefaultErrorIcon = _ => MaterialIcon.Error;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultErrorAnimationType = _ => MaterialAnimation.ErrorAnimationType;

    private readonly Dictionary<MaterialInputTypeStates, object> _backgroundColors = new()
    {
        { MaterialInputTypeStates.FilledDisabled, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerHighest.WithAlpha(0.04f), Dark = MaterialDarkTheme.SurfaceContainerHighest.WithAlpha(0.04f) } },
        { MaterialInputTypeStates.FilledFocused, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerHighest, Dark = MaterialDarkTheme.SurfaceContainerHighest } },
        { MaterialInputTypeStates.FilledNormal, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerHighest, Dark = MaterialDarkTheme.SurfaceContainerHighest } },
        { MaterialInputTypeStates.FilledError, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerHighest, Dark = MaterialDarkTheme.SurfaceContainerHighest } },
        { MaterialInputTypeStates.FilledErrorFocused, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerHighest, Dark = MaterialDarkTheme.SurfaceContainerHighest } },
        { MaterialInputTypeStates.OutlinedDisabled, new AppThemeBindingExtension { Light = MaterialLightTheme.Surface, Dark = MaterialDarkTheme.Surface } },
        { MaterialInputTypeStates.OutlinedFocused, new AppThemeBindingExtension { Light = MaterialLightTheme.Surface, Dark = MaterialDarkTheme.Surface } },
        { MaterialInputTypeStates.OutlinedNormal, new AppThemeBindingExtension { Light = MaterialLightTheme.Surface, Dark = MaterialDarkTheme.Surface } },
        { MaterialInputTypeStates.OutlinedError, new AppThemeBindingExtension { Light = MaterialLightTheme.Surface, Dark = MaterialDarkTheme.Surface } },
        { MaterialInputTypeStates.OutlinedErrorFocused, new AppThemeBindingExtension { Light = MaterialLightTheme.Surface, Dark = MaterialDarkTheme.Surface } },
    };

    private readonly Dictionary<MaterialInputType, CornerRadius> _cornerRadius = new()
    {
        { MaterialInputType.Filled, new CornerRadius(4,4,0,0) },
        { MaterialInputType.Outlined, new CornerRadius(4) }
    };

    private readonly Dictionary<MaterialInputTypeStates, double> _borderWidths = new()
    {
        { MaterialInputTypeStates.FilledDisabled, 1 },
        { MaterialInputTypeStates.FilledFocused, 2 },
        { MaterialInputTypeStates.FilledNormal, 1},
        { MaterialInputTypeStates.FilledError, 1 },
        { MaterialInputTypeStates.FilledErrorFocused, 2 },
        { MaterialInputTypeStates.OutlinedDisabled, 1 },
        { MaterialInputTypeStates.OutlinedFocused, 2 },
        { MaterialInputTypeStates.OutlinedNormal, 1 },
        { MaterialInputTypeStates.OutlinedError, 1 },
        { MaterialInputTypeStates.OutlinedErrorFocused, 2 }
    };

    // LabelMargin and LabelPadding get a per-type default on every layout update (type, focus or error changes),
    // which used to overwrite a value set by the developer. These flags remember a value that didn't come from here.
    private bool _isApplyingDefaultLabelLayout;
    private bool _isLabelMarginSetByUser;
    private bool _isLabelPaddingSetByUser;

    private readonly Dictionary<MaterialInputType, Thickness> _defaultLabelPadding = new()
    {
        { MaterialInputType.Filled, new Thickness(0) },
        { MaterialInputType.Outlined, new Thickness(4,1) }
    };
    
    #endregion Attributes

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Type">Type</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialInputType), typeof(MaterialInputBase), defaultValue: DefaultInputType, defaultBindingMode: BindingMode.OneTime, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.UpdateLayoutAfterTypeChanged(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(MaterialInputBase), defaultValue: DefaultIsEnabled, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.SetIsEnabled(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Label">Label</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(nameof(Label), typeof(string), typeof(MaterialInputBase));

    /// <summary>
    /// The backing store for the <see cref="Placeholder">Placeholder</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(nameof(Placeholder), typeof(string), typeof(MaterialInputBase), propertyChanged: (bindableObject, _, newValue) =>
    {
        if(bindableObject is MaterialInputBase self && newValue is string value && string.IsNullOrWhiteSpace(self.Label))
        {
            self.Label = value;
        }
    });
    
    /// <summary>
    /// The backing store for the <see cref="AlwaysShowLabel">AlwaysShowLabel</see> bindable property.
    /// </summary>
    public static readonly BindableProperty AlwaysShowLabelProperty = BindableProperty.Create(nameof(AlwaysShowLabel), typeof(bool), typeof(MaterialInputBase), defaultValue: DefaultAlwaysShowLabel);

    /// <summary>
    /// The backing store for the <see cref="SupportingText">SupportingText</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingTextProperty = BindableProperty.Create(nameof(SupportingText), typeof(string), typeof(MaterialInputBase));

    /// <summary>
    /// The backing store for the <see cref="TextColor">TextColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="LeadingIconTintColor">LeadingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconTintColorProperty = BindableProperty.Create(nameof(LeadingIconTintColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="TrailingIconTintColor">TrailingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconTintColorProperty = BindableProperty.Create(nameof(TrailingIconTintColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="Background">Background</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundProperty = BindableProperty.Create(nameof(Background), typeof(Brush), typeof(MaterialInputBase), defaultValue: DefaultBackground, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.SetBackground(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialInputBase), defaultValue: null, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.SetBackgroundColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BorderWidth">BorderWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderWidthProperty = BindableProperty.Create(nameof(BorderWidth), typeof(double), typeof(MaterialInputBase), defaultValue: DefaultBorderWidth, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.SetBorderWidth(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="InternalBorderWidth">InternalBorderWidth</see> bindable property.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    internal static readonly BindableProperty InternalBorderWidthProperty = BindableProperty.Create(nameof(InternalBorderWidth), typeof(double), typeof(MaterialInputBase), defaultValue: DefaultBorderWidth);

    /// <summary>
    /// The backing store for the <see cref="BorderColor">BorderColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultBorderColor);

    /// <summary>
    /// The backing store for the <see cref="CornerRadius">CornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(nameof(CornerRadius), typeof(CornerRadius), typeof(MaterialInputBase), defaultValue: DefaultCornerRadius, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase self)
        {
            self.SetCornerRadius(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="LeadingIcon">LeadingIcon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(nameof(LeadingIcon), typeof(ImageSource), typeof(MaterialInputBase));

    /// <summary>
    /// The backing store for the <see cref="TrailingIcon">TrailingIcon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconProperty = BindableProperty.Create(nameof(TrailingIcon), typeof(ImageSource), typeof(MaterialInputBase));
    
    /// <summary>
    /// The backing store for the <see cref="ErrorIcon">ErrorIcon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ErrorIconProperty = BindableProperty.Create(nameof(ErrorIcon), typeof(ImageSource), typeof(MaterialInputBase), defaultValueCreator: DefaultErrorIcon);

    /// <summary>
    /// The backing store for the <see cref="IsFocused">IsFocused</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty IsFocusedProperty = BindableProperty.Create(nameof(IsFocused), typeof(bool), typeof(MaterialInputBase), defaultValue: false);

    /// <summary>
    /// The backing store for the <see cref="HorizontalTextAlignment">HorizontalTextAlignment</see> bindable property.
    /// </summary>
    public static readonly BindableProperty HorizontalTextAlignmentProperty = BindableProperty.Create(nameof(HorizontalTextAlignment), typeof(TextAlignment), typeof(MaterialInputBase), defaultValue: DefaultHorizontalTextAlignment);

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialInputBase), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialInputBase), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="FontAttributes">FontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(MaterialInputBase), defaultValue: null);
    
    /// <summary>
    /// The backing store for the <see cref="PlaceholderFontFamily">PlaceholderFontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PlaceholderFontFamilyProperty = BindableProperty.Create(nameof(PlaceholderFontFamily), typeof(string), typeof(MaterialInputBase), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="PlaceholderSize">PlaceholderSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PlaceholderSizeProperty = BindableProperty.Create(nameof(PlaceholderSize), typeof(double), typeof(MaterialInputBase), defaultValueCreator: DefaultFontSize);
    
    /// <summary>
    /// The backing store for the <see cref="PlaceholderColor">PlaceholderColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PlaceholderColorProperty = BindableProperty.Create(nameof(PlaceholderColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultPlaceholderColor);

    /// <summary>
    /// The backing store for the <see cref="PlaceholderLineBreakMode">PlaceholderLineBreakMode</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PlaceholderLineBreakModeProperty = BindableProperty.Create(nameof(PlaceholderLineBreakMode), typeof(LineBreakMode), typeof(MaterialInputBase), defaultValue: LineBreakMode.NoWrap);

    /// <summary>
    /// The backing store for the <see cref="LabelColor">LabelColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelColorProperty = BindableProperty.Create(nameof(LabelColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultLabelColor);

    /// <summary>
    /// The backing store for the <see cref="LabelSize">LabelSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelSizeProperty = BindableProperty.Create(nameof(LabelSize), typeof(double), typeof(MaterialInputBase), defaultValueCreator: DefaultLabelSize);
    
    /// <summary>
    /// The backing store for the <see cref="LabelFontFamily">LabelFontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelFontFamilyProperty = BindableProperty.Create(nameof(LabelFontFamily), typeof(string), typeof(MaterialInputBase), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="LabelMargin">LabelMargin</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelMarginProperty = BindableProperty.Create(nameof(LabelMargin), typeof(Thickness), typeof(MaterialInputBase), defaultValue: DefaultLabelMargin, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase { _isApplyingDefaultLabelLayout: false } self)
        {
            self._isLabelMarginSetByUser = true;
        }
    });
    
    /// <summary>
    /// The backing store for the <see cref="LabelPadding">LabelPadding</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelPaddingProperty = BindableProperty.Create(nameof(LabelPadding), typeof(Thickness), typeof(MaterialInputBase), defaultValue: DefaultLabelPadding, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialInputBase { _isApplyingDefaultLabelLayout: false } self)
        {
            self._isLabelPaddingSetByUser = true;
        }
    });

    /// <summary>
    /// The backing store for the <see cref="LabelLineBreakMode">LabelLineBreakMode</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelLineBreakModeProperty = BindableProperty.Create(nameof(LabelLineBreakMode), typeof(LineBreakMode), typeof(MaterialInputBase), defaultValue: LineBreakMode.NoWrap);

    /// <summary>
    /// The backing store for the <see cref="SupportingColor">SupportingColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingColorProperty = BindableProperty.Create(nameof(SupportingColor), typeof(Color), typeof(MaterialInputBase), defaultValueCreator: DefaultSupportingTextColor);

    /// <summary>
    /// The backing store for the <see cref="SupportingSize">SupportingSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingSizeProperty = BindableProperty.Create(nameof(SupportingSize), typeof(double), typeof(MaterialInputBase), defaultValueCreator: DefaultSupportingSize);

    /// <summary>
    /// The backing store for the <see cref="SupportingFontFamily">SupportingFontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingFontFamilyProperty = BindableProperty.Create(nameof(SupportingFontFamily), typeof(string), typeof(MaterialInputBase), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="SupportingMargin">SupportingMargin</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingMarginProperty = BindableProperty.Create(nameof(SupportingMargin), typeof(Thickness), typeof(MaterialInputBase), defaultValue: DefaultSupportingMargin);

    /// <summary>
    /// The backing store for the <see cref="SupportingLineBreakMode">SupportingLineBreakMode</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SupportingLineBreakModeProperty = BindableProperty.Create(nameof(SupportingLineBreakMode), typeof(LineBreakMode), typeof(MaterialInputBase), defaultValue: LineBreakMode.NoWrap);

    /// <summary>
    /// The backing store for the <see cref="LeadingIconCommand">LeadingIconCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconCommandProperty = BindableProperty.Create(nameof(LeadingIconCommand), typeof(ICommand), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="LeadingIconCommandParameter">LeadingIconCommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconCommandParameterProperty = BindableProperty.Create(nameof(LeadingIconCommandParameter), typeof(object), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="TrailingIconCommand">TrailingIconCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconCommandProperty = BindableProperty.Create(nameof(TrailingIconCommand), typeof(ICommand), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="TrailingIconCommandParameter">TrailingIconCommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconCommandParameterProperty = BindableProperty.Create(nameof(TrailingIconCommandParameter), typeof(object), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="FocusedCommand">FocusedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FocusedCommandProperty = BindableProperty.Create(nameof(FocusedCommand), typeof(ICommand), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="UnfocusedCommand">UnfocusedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty UnfocusedCommandProperty = BindableProperty.Create(nameof(UnfocusedCommand), typeof(ICommand), typeof(MaterialInputBase), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="HasError">HasError</see> bindable property.
    /// </summary>
    public static readonly BindableProperty HasErrorProperty = BindableProperty.Create(nameof(HasError), typeof(bool), typeof(MaterialInputBase), defaultValue: false, propertyChanged: (bindableObject, _, _) =>
    {
        if (bindableObject is MaterialInputBase self)
        {
            self.SetHasError(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="ErrorAnimationType">ErrorAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ErrorAnimationTypeProperty = BindableProperty.Create(nameof(ErrorAnimationType), typeof(ErrorAnimationTypes), typeof(MaterialInputBase), defaultValueCreator: DefaultErrorAnimationType);

    /// <summary>
    /// The backing store for the <see cref="ErrorAnimation">ErrorAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ErrorAnimationProperty = BindableProperty.Create(nameof(ErrorAnimation), typeof(IErrorAnimation), typeof(MaterialInputBase));

    /// <summary>
    /// The backing store for the <see cref="HeightRequest">HeightRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty HeightRequestProperty = BindableProperty.Create(nameof(HeightRequest), typeof(double), typeof(MaterialInputBase), defaultValue: DefaultHeightRequest);

    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialInputBase), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Gets or sets the input type according to <see cref="MaterialInputType">MaterialInputType</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialInputType.Filled">MaterialInputType.Filled</see>
    /// </default>
    public MaterialInputType Type
    {
        get => (MaterialInputType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the input is enabled. This is a bindable property.
    /// </summary>
    /// <default>
    /// True
    /// </default>
    public new bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets a <see cref="Brush">Brush</see> that describes the background of the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public new Brush Background
    {
        get => (Brush)GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets a color that describes the background color of the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>. When not set, the color depends on <see cref="Type">Type</see>. Filled: Light: <see cref="MaterialLightTheme.SurfaceContainerHighest">MaterialLightTheme.SurfaceContainerHighest</see> - Dark: <see cref="MaterialDarkTheme.SurfaceContainerHighest">MaterialDarkTheme.SurfaceContainerHighest</see>. Outlined: Light: <see cref="MaterialLightTheme.Surface">MaterialLightTheme.Surface</see> - Dark: <see cref="MaterialDarkTheme.Surface">MaterialDarkTheme.Surface</see>
    /// </default>
    public new Color? BackgroundColor
    {
        get => (Color?)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets a color that describes the border stroke color of the input. This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    /// <remarks>This property has no effect if <see cref="BorderWidth">BorderWidth</see> is set to 0.</remarks>
    public Color BorderColor
    {
        get => (Color)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius for the input, in device-independent units. This is a bindable property.
    /// </summary>
    /// <default>
    /// Filled: CornerRadius(4,4,0,0) - Outlined: CornerRadius(4)
    /// </default>
    /// <remarks>When <see cref="Type">Type</see> is <see cref="MaterialInputType.Filled">MaterialInputType.Filled</see>, only the top corners of the value are used: the bottom corners are always 0.</remarks>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the border, in device-independent units. This is a bindable property.
    /// </summary>
    /// <default>
    /// 1
    /// </default>
    /// <remarks>Set this value to a non-zero value in order to have a visible border. While it keeps its default value, the border width follows the Material Design specification for the current state (2 when focused).</remarks>
    public double BorderWidth
    {
        get => (double)GetValue(BorderWidthProperty);
        set => SetValue(BorderWidthProperty, value);
    }

    /// <summary>
    /// This property is for internal use by the control. <see cref="BorderWidth">BorderWidth</see> property should be used instead.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public double InternalBorderWidth
    {
        get => (double)GetValue(InternalBorderWidthProperty);
        set => SetValue(InternalBorderWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets a leading icon (bitmap image) displayed on the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>For more options see <see cref="MaterialIconButton">MaterialIconButton</see>.</remarks>
    public ImageSource LeadingIcon
    {
        get => (ImageSource)GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    /// <summary>
    /// Gets or sets a trailing icon (bitmap image) displayed on the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>. <see cref="MaterialPicker">MaterialPicker</see>, <see cref="MaterialDatePicker">MaterialDatePicker</see> and <see cref="MaterialTimePicker">MaterialTimePicker</see> default to <see cref="MaterialIcon.Picker">MaterialIcon.Picker</see>, <see cref="MaterialIcon.DatePicker">MaterialIcon.DatePicker</see> and <see cref="MaterialIcon.TimePicker">MaterialIcon.TimePicker</see> respectively.
    /// </default>
    /// <remarks>For more options see <see cref="MaterialIconButton">MaterialIconButton</see>.</remarks>
    public ImageSource TrailingIcon
    {
        get => (ImageSource)GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the trailing icon displayed when the input has an error. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialIcon.Error">MaterialIcon.Error</see>
    /// </default>
    /// <remarks>For more options see <see cref="MaterialIconButton">MaterialIconButton</see>.</remarks>
    public ImageSource ErrorIcon
    {
        get => (ImageSource)GetValue(ErrorIconProperty);
        set => SetValue(ErrorIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the text displayed as the placeholder of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>If <see cref="Label">Label</see> is empty, setting the placeholder also sets the label to the same text.</remarks>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the text displayed as the label of the input.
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
    /// Gets or sets whether the label is always displayed.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// False
    /// </default>
    public bool AlwaysShowLabel
    {
        get => (bool)GetValue(AlwaysShowLabelProperty);
        set => SetValue(AlwaysShowLabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the text displayed as the supporting text of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public string SupportingText
    {
        get => (string)GetValue(SupportingTextProperty);
        set => SetValue(SupportingTextProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the text of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurface">MaterialLightTheme.OnSurface</see> - Dark: <see cref="MaterialDarkTheme.OnSurface">MaterialDarkTheme.OnSurface</see>
    /// </default>
    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

#nullable enable
    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the leading icon of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color? LeadingIconTintColor
    {
        get => (Color?)GetValue(LeadingIconTintColorProperty);
        set => SetValue(LeadingIconTintColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the trailing icon of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color? TrailingIconTintColor
    {
        get => (Color?)GetValue(TrailingIconTintColorProperty);
        set => SetValue(TrailingIconTintColorProperty, value);
    }
#nullable disable

    /// <summary>
    /// Gets or sets whether the input has focus. This is a bindable property.
    /// </summary>
    /// <remarks>This value is updated by the control when the inner input gains or loses focus.</remarks>
    /// <default>
    /// False
    /// </default>
    public new bool IsFocused
    {
        get => (bool)GetValue(IsFocusedProperty);
        set => SetValue(IsFocusedProperty, value);
    }

    /// <summary>
    /// Gets or sets the horizontal text alignment for the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextAlignment.Start">TextAlignment.Start</see>
    /// </default>
    public TextAlignment HorizontalTextAlignment
    {
        get => (TextAlignment)GetValue(HorizontalTextAlignmentProperty);
        set => SetValue(HorizontalTextAlignmentProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the input is tapped.
    /// </summary>
    /// <default>
    /// A command that focuses the input.
    /// </default>
    /// <remarks>This property is used internally, and it's recommended to avoid setting it directly.</remarks>
    public ICommand InputTapCommand { get; set; }

    /// <summary>
    /// Gets or sets the font family for the text of the input.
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
    /// Gets or sets the font size for the text of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>: Tablet = 19 / Phone = 16
    /// </default>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that indicates whether the font for the text of this input is bold, italic, or neither.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="FontAttributes.None">FontAttributes.None</see>
    /// </default>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributesProperty);
        set => SetValue(FontAttributesProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the font family for the placeholder.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string PlaceholderFontFamily
    {
        get => (string)GetValue(PlaceholderFontFamilyProperty);
        set => SetValue(PlaceholderFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size for the placeholder.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see>: Tablet = 19 / Phone = 16
    /// </default>
    public double PlaceholderSize
    {
        get => (double)GetValue(PlaceholderSizeProperty);
        set => SetValue(PlaceholderSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the text color for the placeholder.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color PlaceholderColor
    {
        get => (Color)GetValue(PlaceholderColorProperty);
        set => SetValue(PlaceholderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the line break mode for the placeholder.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="LineBreakMode.NoWrap">LineBreakMode.NoWrap</see>
    /// </default>
    public LineBreakMode PlaceholderLineBreakMode
    {
        get => (LineBreakMode)GetValue(PlaceholderLineBreakModeProperty);
        set => SetValue(PlaceholderLineBreakModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the text color for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color LabelColor
    {
        get => (Color)GetValue(LabelColorProperty);
        set => SetValue(LabelColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodySmall">MaterialFontSize.BodySmall</see>: Tablet = 15 / Phone = 12
    /// </default>
    public double LabelSize
    {
        get => (double)GetValue(LabelSizeProperty);
        set => SetValue(LabelSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string LabelFontFamily
    {
        get => (string)GetValue(LabelFontFamilyProperty);
        set => SetValue(LabelFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Filled: Thickness(0). Outlined: Thickness(12,0,0,0)
    /// </default>
    /// <remarks>While it isn't set, the value follows <see cref="Type">Type</see>. Once you set it, your value is kept when the type, focus or error state changes.</remarks>
    public Thickness LabelMargin
    {
        get => (Thickness)GetValue(LabelMarginProperty);
        set => SetValue(LabelMarginProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the padding for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Filled: Thickness(0). Outlined: Thickness(4,1)
    /// </default>
    /// <remarks>While it isn't set, the value follows <see cref="Type">Type</see>. Once you set it, your value is kept when the type, focus or error state changes.</remarks>
    public Thickness LabelPadding
    {
        get => (Thickness)GetValue(LabelPaddingProperty);
        set => SetValue(LabelPaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the line break mode for the label. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="LineBreakMode.NoWrap">LineBreakMode.NoWrap</see>
    /// </default>
    public LineBreakMode LabelLineBreakMode
    {
        get => (LineBreakMode)GetValue(LabelLineBreakModeProperty);
        set => SetValue(LabelLineBreakModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the text color for the supporting text. This is a bindable property.
    /// </summary>
    /// <default>
    ///  Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color SupportingColor
    {
        get => (Color)GetValue(SupportingColorProperty);
        set => SetValue(SupportingColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the supporting text. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string SupportingFontFamily
    {
        get => (string)GetValue(SupportingFontFamilyProperty);
        set => SetValue(SupportingFontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size for the supporting text. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodySmall">MaterialFontSize.BodySmall</see>: Tablet = 15 / Phone = 12
    /// </default>
    public double SupportingSize
    {
        get => (double)GetValue(SupportingSizeProperty);
        set => SetValue(SupportingSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin for the supporting text. This is a bindable property.
    /// </summary>
    /// <default>
    /// Thickness(16, 4)
    /// </default>
    public Thickness SupportingMargin
    {
        get => (Thickness)GetValue(SupportingMarginProperty);
        set => SetValue(SupportingMarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the line break mode for the supporting text. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="LineBreakMode.NoWrap">LineBreakMode.NoWrap</see>
    /// </default>
    public LineBreakMode SupportingLineBreakMode
    {
        get => (LineBreakMode)GetValue(SupportingLineBreakModeProperty);
        set => SetValue(SupportingLineBreakModeProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the leading icon is tapped. This is a bindable property.
    /// </summary>
    /// <default>
    /// A command that focuses the input.
    /// </default>
    public ICommand LeadingIconCommand
    {
        get => (ICommand)GetValue(LeadingIconCommandProperty);
        set => SetValue(LeadingIconCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the parameter to pass to <see cref="LeadingIconCommand">LeadingIconCommand</see>. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public object LeadingIconCommandParameter
    {
        get => GetValue(LeadingIconCommandParameterProperty);
        set => SetValue(LeadingIconCommandParameterProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the trailing icon is tapped. This is a bindable property.
    /// </summary>
    /// <default>
    /// A command that focuses the input.
    /// </default>
    public ICommand TrailingIconCommand
    {
        get => (ICommand)GetValue(TrailingIconCommandProperty);
        set => SetValue(TrailingIconCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the parameter to pass to <see cref="TrailingIconCommand">TrailingIconCommand</see>. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public object TrailingIconCommandParameter
    {
        get => GetValue(TrailingIconCommandParameterProperty);
        set => SetValue(TrailingIconCommandParameterProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the input gains focus. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>The command is executed with a <see langword="null"/> parameter.</remarks>
    public ICommand FocusedCommand
    {
        get => (ICommand)GetValue(FocusedCommandProperty);
        set => SetValue(FocusedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the input loses focus. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>The command is executed with a <see langword="null"/> parameter.</remarks>
    public ICommand UnfocusedCommand
    {
        get => (ICommand)GetValue(UnfocusedCommandProperty);
        set => SetValue(UnfocusedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the input has an error. This is a bindable property.
    /// </summary>
    /// <default>
    /// False
    /// </default>
    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    /// <summary>
    /// Gets or sets the animation type to be executed when the control has an error.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialAnimation.ErrorAnimationType">MaterialAnimation.ErrorAnimationType</see>: <see cref="ErrorAnimationTypes.None">ErrorAnimationTypes.None</see>
    /// </default>
    /// <remarks>
    /// This property will only be considered if the <see cref="ErrorAnimation">ErrorAnimation</see> property is <see langword="null"/>.
    /// </remarks>
    public ErrorAnimationTypes ErrorAnimationType
    {
        get => (ErrorAnimationTypes)GetValue(ErrorAnimationTypeProperty);
        set => SetValue(ErrorAnimationTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets a custom animation to be executed when the control has an error.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// When this property is set, the <see cref="ErrorAnimationType">ErrorAnimationType</see> property is ignored.
    /// </remarks>
    public IErrorAnimation ErrorAnimation
    {
        get => (IErrorAnimation)GetValue(ErrorAnimationProperty);
        set => SetValue(ErrorAnimationProperty, value);
    }

    /// <summary>
    /// Gets or sets the desired height of the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// 48
    /// </default>
    public new double HeightRequest
    {
        get => (double)GetValue(HeightRequestProperty);
        set => SetValue(HeightRequestProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// This value may only be set once on an element.
    /// 
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The main input control (e.g., <see cref="Entry">Entry</see>, <see cref="Editor">Editor</see>, <see cref="Picker">Picker</see>, etc.) uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The hint label uses the identifier "{AutomationId}_Hint".
    /// - The supporting text label uses the identifier "{AutomationId}_SupportingText".
    /// - The placeholder text label uses the identifier "{AutomationId}_Placeholder".
    /// - The leading icon button uses the identifier "{AutomationId}_LeadingIcon".
    /// - The trailing icon button uses the identifier "{AutomationId}_TrailingIcon".
    /// 
    /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
    /// </remarks>
    public new string AutomationId
    {
        get => (string)GetValue(AutomationIdProperty);
        set => SetValue(AutomationIdProperty, value);
    }
    
    #endregion Properties

    #region Events
    
    /// <summary>
    /// Occurs when the input gains focus.
    /// </summary>
    public new event EventHandler<FocusEventArgs> Focused;

    /// <summary>
    /// Occurs when the input loses focus.
    /// </summary>
    public new event EventHandler<FocusEventArgs> Unfocused;
    
    #endregion Events
    
    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialInputBase">MaterialInputBase</see> class.
    /// </summary>
    protected MaterialInputBase()
    {
        InitializeComponent();

        UpdateLayoutAfterTypeChanged(Type);
    }

    #endregion Constructor

    #region Methods

    private void SetLabelMargin(MaterialInputType type)
    {
        if (_isLabelMarginSetByUser) return;

        _isApplyingDefaultLabelLayout = true;
        try
        {
            LabelMargin = GetDefaultLabelMargin(type);
        }
        finally
        {
            _isApplyingDefaultLabelLayout = false;
        }
    }

    private Thickness GetDefaultLabelMargin(MaterialInputType type)
    {
        _defaultLabelPadding.TryGetValue(type, out Thickness labelPadding);
        return type switch
        {
            MaterialInputType.Outlined => new Thickness(DefaultSupportingMargin.Left - DefaultLabelMargin.Left - labelPadding.Left, 0, 0, 0),
            _ => DefaultLabelMargin
        };
    }
    
    private void SetLabelPadding(MaterialInputType type)
    {
        if (_isLabelPaddingSetByUser || !_defaultLabelPadding.TryGetValue(type, out Thickness padding)) return;

        _isApplyingDefaultLabelLayout = true;
        try
        {
            LabelPadding = padding;
        }
        finally
        {
            _isApplyingDefaultLabelLayout = false;
        }
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == nameof(Window) && Window != null)
        {
            // Window property is set with a value when the view is appearing
            OnAppearing();
        }
        else if (propertyName == nameof(Window) && Window == null)
        {
            // Window property is set on null when the view is disappearing
            OnDisappearing();
        }
    }

    private void OnAppearing()
    {
        // Add tap gesture to the input control to do focus
        var border = (BorderButton)GetTemplateChild("InputBorder");
        if (border != null)
        {
            border.Command = InputTapCommand;
        }

        OnControlAppearing();
        SetControlTemplate(Type);
    }

    /// <summary>
    /// Called when the input is added to a window, before <see cref="SetControlTemplate(MaterialInputType)">SetControlTemplate</see>.
    /// Subscribe here to the events of the inner control, such as its focus changes.
    /// </summary>
    protected abstract void OnControlAppearing();

    private void OnDisappearing()
    {
        OnControlDisappearing();
    }

    /// <summary>
    /// Called when the input is removed from its window.
    /// Unsubscribe here from the events subscribed in <see cref="OnControlAppearing">OnControlAppearing</see>.
    /// </summary>
    protected abstract void OnControlDisappearing();

    /// <summary>
    /// Applies the template, enabled state, corner radius, label margin and padding, border width and background
    /// that match the given type and the current focus and error state.
    /// </summary>
    /// <param name="type">The input type to apply.</param>
    protected void UpdateLayoutAfterTypeChanged(MaterialInputType type)
    {
        SetTemplate(type);
        SetIsEnabled(type);
        SetCornerRadius(type);
        SetLabelMargin(type);
        SetLabelPadding(type);
        SetBorderWidth(type);

        UpdateLayoutAfterStatusChanged(type);
    }

    private void SetHasError(MaterialInputType type)
    {
        UpdateLayoutAfterTypeChanged(type);

        if (HasError
            && (ErrorAnimationType != ErrorAnimationTypes.None || ErrorAnimation != null))
        {
            _ = ErrorAnimationManager.AnimateAsync(this);
        }
    }

    private void SetBorderWidth(MaterialInputType type)
    {
        if (!BorderWidth.Equals(DefaultBorderWidth))
        {
            // Set by user
            this.InternalBorderWidth = this.BorderWidth;
        }
        else if (_borderWidths.TryGetValue(GetCurrentTypeState(type), out double borderWidth))
        {
            // Default Material value according to Type
            this.InternalBorderWidth = borderWidth;
        }
    }

    private void UpdateLayoutAfterStatusChanged(MaterialInputType type)
    {
        SetBackground(type);
        SetBackgroundColor(type);
    }

    private void SetTemplate(MaterialInputType type)
    {
        if (type == MaterialInputType.Filled && Resources.TryGetValue("FilledControlTemplate", out object filledTemplate) && filledTemplate is ControlTemplate filledControlTemplate)
        {
            ControlTemplate = filledControlTemplate;
        }
        else if (type == MaterialInputType.Outlined && Resources.TryGetValue("OutlinedControlTemplate", out object outlinedTemplate) && outlinedTemplate is ControlTemplate outlinedControlTemplate)
        {
            ControlTemplate = outlinedControlTemplate;
        }
    }

    /// <summary>
    /// Adjusts the inner control to the given type, for example its alignment and margins.
    /// Called when the input appears.
    /// </summary>
    /// <param name="type">The input type to apply.</param>
    protected abstract void SetControlTemplate(MaterialInputType type);

    private MaterialInputTypeStates GetCurrentTypeState(MaterialInputType type)
    {
        if (IsFocused && HasError) 
            return type == MaterialInputType.Filled ? MaterialInputTypeStates.FilledErrorFocused : MaterialInputTypeStates.OutlinedErrorFocused;
        if (IsFocused)
            return type == MaterialInputType.Filled ? MaterialInputTypeStates.FilledFocused : MaterialInputTypeStates.OutlinedFocused;
        if (HasError)
            return type == MaterialInputType.Filled ? MaterialInputTypeStates.FilledError : MaterialInputTypeStates.OutlinedError;
        if (!IsEnabled)
            return type == MaterialInputType.Filled ? MaterialInputTypeStates.FilledDisabled : MaterialInputTypeStates.OutlinedDisabled;
        
        return type == MaterialInputType.Filled ? MaterialInputTypeStates.FilledNormal : MaterialInputTypeStates.OutlinedNormal;
    }

    /// <summary>
    /// Gets the name of the visual state that matches the current focus, error and enabled state.
    /// </summary>
    /// <returns>One of the <see cref="MaterialInputCommonStates">MaterialInputCommonStates</see> names.</returns>
    protected string GetCurrentVisualState()
    {
        if (IsFocused)
            return HasError ? MaterialInputCommonStates.ErrorFocused : MaterialInputCommonStates.Focused;
        else if (HasError)
            return MaterialInputCommonStates.Error;
        else if (!IsEnabled)
            return MaterialInputCommonStates.Disabled;
        
        return MaterialInputCommonStates.Normal;
    }

    private void SetIsEnabled(MaterialInputType type)
    {
        SetControlIsEnabled();
        VisualStateManager.GoToState(this, GetCurrentVisualState());
        UpdateLayoutAfterStatusChanged(type);
    }

    /// <summary>
    /// Applies <see cref="IsEnabled">IsEnabled</see> to the inner control.
    /// Called when the type or the enabled state changes.
    /// </summary>
    protected abstract void SetControlIsEnabled();
    
    /// <summary>
    /// Handles a focus change of the inner control: updates <see cref="IsFocused">IsFocused</see>, the visual state and the layout,
    /// then runs <see cref="FocusedCommand">FocusedCommand</see> or <see cref="UnfocusedCommand">UnfocusedCommand</see> and raises <see cref="Focused">Focused</see> or <see cref="Unfocused">Unfocused</see>.
    /// </summary>
    /// <param name="sender">The inner control.</param>
    /// <param name="e">The focus event data.</param>
    protected virtual void ContentFocusChanged(object sender, FocusEventArgs e)
    {
        IsFocused = e.IsFocused;
        VisualStateManager.GoToState(this, GetCurrentVisualState());
        UpdateLayoutAfterTypeChanged(Type);

        if (IsFocused)
        {
            if (CanExecuteFocusedCommand())
            {
                FocusedCommand?.Execute(null);
            }
            Focused?.Invoke(this, e);
        }
        else if (!IsFocused)
        {
            if (CanExecuteUnfocusedCommand())
            {
                UnfocusedCommand?.Execute(null);    
            }
            Unfocused?.Invoke(this, e);
        }
    }
    
    /// <summary>
    /// Determines whether <see cref="FocusedCommand">FocusedCommand</see> runs when the input gets focus.
    /// </summary>
    /// <returns><see langword="true"/> when the command is set and can run; otherwise, <see langword="false"/>.</returns>
    protected virtual bool CanExecuteFocusedCommand()
    {
        return FocusedCommand?.CanExecute(null) ?? false;
    }

    /// <summary>
    /// Determines whether <see cref="UnfocusedCommand">UnfocusedCommand</see> runs when the input loses focus.
    /// </summary>
    /// <returns><see langword="true"/> when the command is set and can run; otherwise, <see langword="false"/>.</returns>
    protected virtual bool CanExecuteUnfocusedCommand()
    {
        return UnfocusedCommand?.CanExecute(null) ?? false;
    }

    private void SetBackground(MaterialInputType type)
    {
        var inputBorder = (BorderButton)GetTemplateChild("InputBorder");
        if (inputBorder != null)
        {
            SetBackgroundToView(type, inputBorder);
        }
    }

    private void SetBackgroundToView(MaterialInputType type, View view)
    {
        if (_backgroundColors.TryGetValue(GetCurrentTypeState(type), out object background) && background != null)
        {
            if ((Background == null && DefaultBackground != null) || !Background.Equals(DefaultBackground))
            {
                // Set by user
                view.Background = Background;
            }
        }
        else
        {
            // Unsupported for current input type, ignore
            view.Background = DefaultBackground;
        }
    }

    private void SetBackgroundColor(MaterialInputType type)
    {
        var inputBorder = (BorderButton)GetTemplateChild("InputBorder");
        if (inputBorder != null)
        {
            SetBackgroundColorToView(type, inputBorder);
        }

        if (type == MaterialInputType.Outlined)
        {
            var outlinedHintContainerBackground = (ContentView)GetTemplateChild("OutlinedHintContainerBackground");
            if (outlinedHintContainerBackground != null)
            {
                SetBackgroundColorToView(type, outlinedHintContainerBackground);
            }
        }
    }

    private void SetBackgroundColorToView(MaterialInputType type, View view)
    {
        if (_backgroundColors.TryGetValue(GetCurrentTypeState(type), out object background) && background != null)
        {
            if (BackgroundColor == null)
            {
                // Default Material value according to Type
                if (background is Color backgroundColor)
                {
                    view.BackgroundColor = backgroundColor;
                }
                else if (background is AppThemeBindingExtension theme)
                {
                    view.SetAppTheme(View.BackgroundColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                view.BackgroundColor = BackgroundColor;
            }
        }
    }

    private void SetCornerRadius(MaterialInputType type)
    {
        var inputBorder = (BorderButton)GetTemplateChild("InputBorder");
        if (inputBorder != null)
        {
            if (_cornerRadius.TryGetValue(type, out CornerRadius cornerRadius))
            {
                if (CornerRadius.Equals(DefaultCornerRadius))
                {
                    // Default Material value according to Type
                    inputBorder.StrokeShape = new RoundRectangle { CornerRadius = cornerRadius };
                }
                else if (type == MaterialInputType.Outlined)
                {
                    // Set by user
                    inputBorder.StrokeShape = new RoundRectangle { CornerRadius = CornerRadius };
                }
                else if (type == MaterialInputType.Filled)
                {
                    // Set by user. Filled inputs have square bottom corners, so only the top ones apply. A value with
                    // both bottom corners at 0 (e.g. 8,8,0,0) used to be ignored and the default kept.
                    inputBorder.StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(CornerRadius.TopLeft, CornerRadius.TopRight, 0, 0) };
                }
            }
            else
            {
                // Unsupported for current input type, ignore
                inputBorder.StrokeShape = new RoundRectangle { CornerRadius = DefaultCornerRadius };
            }
        }
    }

    #endregion Methods

    #region Styles

    /// <summary>
    /// Creates the visual states shared by the inputs: the colors of the Normal, Disabled, Focused and Error states, and an
    /// ErrorFocused state with no setters.
    /// </summary>
    /// <returns>A list with the CommonStates visual state group.</returns>
    /// <remarks>
    /// The library no longer uses this method. The inputs take their visual states from their default styles, such as
    /// <see cref="MaterialTextFieldStyles">MaterialTextFieldStyles</see>, which follow light and dark theme changes. This method reads the colors of the
    /// current theme once, so its states keep those colors after the theme changes. It will be removed in a future major version.
    /// </remarks>
    [Obsolete("The inputs no longer use these visual states: they come from the default style of each input, which follows theme changes. This method will be removed in a future major version.")]
    protected static VisualStateGroupList GetBaseStyles()
    {
        var commonStatesGroup = new VisualStateGroup { Name = nameof(VisualStateManager.CommonStates) };

        var disabled = new VisualState { Name = MaterialInputCommonStates.Disabled };

        disabled.Setters.Add(
            MaterialInputBase.TextColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));

        disabled.Setters.Add(
            MaterialInputBase.LabelColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));
        
        disabled.Setters.Add(
            MaterialInputBase.PlaceholderColorProperty,
            new AppThemeBindingExtension
                {
                    Light = MaterialLightTheme.OnSurface,
                    Dark = MaterialDarkTheme.OnSurface
                }
                .GetValueForCurrentTheme<Color>()
                .WithAlpha(0.38f));

        disabled.Setters.Add(
            MaterialInputBase.SupportingColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));

        disabled.Setters.Add(
            MaterialInputBase.LeadingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));

        disabled.Setters.Add(
            MaterialInputBase.TrailingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));

        disabled.Setters.Add(MaterialButton.ShadowProperty, null);

        disabled.Setters.Add(
            MaterialInputBase.BorderColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>()
            .WithAlpha(0.38f));

        var focused = new VisualState { Name = MaterialInputCommonStates.Focused };

        focused.Setters.Add(
            MaterialInputBase.TextColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>());

        focused.Setters.Add(
            MaterialInputBase.LabelColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Primary,
                Dark = MaterialDarkTheme.Primary
            }
            .GetValueForCurrentTheme<Color>());

        focused.Setters.Add(
            MaterialInputBase.SupportingColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        focused.Setters.Add(
            MaterialInputBase.LeadingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        focused.Setters.Add(
            MaterialInputBase.TrailingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        focused.Setters.Add(MaterialButton.ShadowProperty, null);

        focused.Setters.Add(
            MaterialInputBase.BorderColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Primary,
                Dark = MaterialDarkTheme.Primary
            }
            .GetValueForCurrentTheme<Color>());

        var normal = new VisualState { Name = MaterialInputCommonStates.Normal };

        normal.Setters.Add(
            MaterialInputBase.TextColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>());
        
        normal.Setters.Add(
            MaterialInputBase.PlaceholderColorProperty,
            new AppThemeBindingExtension
                {
                    Light = MaterialLightTheme.OnSurfaceVariant,
                    Dark = MaterialDarkTheme.OnSurfaceVariant
                }
                .GetValueForCurrentTheme<Color>());

        normal.Setters.Add(
            MaterialInputBase.LabelColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        normal.Setters.Add(
            MaterialInputBase.SupportingColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        normal.Setters.Add(
            MaterialInputBase.LeadingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        normal.Setters.Add(
            MaterialInputBase.TrailingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        normal.Setters.Add(MaterialButton.ShadowProperty, null);

        normal.Setters.Add(
            MaterialInputBase.BorderColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        var error = new VisualState { Name = MaterialInputCommonStates.Error };

        error.Setters.Add(
            MaterialInputBase.TextColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurface,
                Dark = MaterialDarkTheme.OnSurface
            }
            .GetValueForCurrentTheme<Color>());

        error.Setters.Add(
            MaterialInputBase.PlaceholderColorProperty,
            new AppThemeBindingExtension
                {
                    Light = MaterialLightTheme.Error,
                    Dark = MaterialDarkTheme.Error
                }
                .GetValueForCurrentTheme<Color>());
        
        error.Setters.Add(
            MaterialInputBase.LabelColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Error,
                Dark = MaterialDarkTheme.Error
            }
            .GetValueForCurrentTheme<Color>());

        error.Setters.Add(
            MaterialInputBase.SupportingColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Error,
                Dark = MaterialDarkTheme.Error
            }
            .GetValueForCurrentTheme<Color>());

        error.Setters.Add(
            MaterialInputBase.BorderColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Error,
                Dark = MaterialDarkTheme.Error
            }
            .GetValueForCurrentTheme<Color>());

        error.Setters.Add(
            MaterialInputBase.LeadingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.OnSurfaceVariant,
                Dark = MaterialDarkTheme.OnSurfaceVariant
            }
            .GetValueForCurrentTheme<Color>());

        error.Setters.Add(
            MaterialInputBase.TrailingIconTintColorProperty,
            new AppThemeBindingExtension
            {
                Light = MaterialLightTheme.Error,
                Dark = MaterialDarkTheme.Error
            }
            .GetValueForCurrentTheme<Color>());
        
        var errorFocused = new VisualState { Name = MaterialInputCommonStates.ErrorFocused };
        error.Setters.ToList().ForEach(s => errorFocused.Setters.Add(s));

        commonStatesGroup.States.Add(disabled);
        commonStatesGroup.States.Add(normal);
        commonStatesGroup.States.Add(focused);
        commonStatesGroup.States.Add(error);
        commonStatesGroup.States.Add(errorFocused);
        
        return [commonStatesGroup];
    }

    #endregion Styles
}

/// <summary>
/// Visual state names used by Material input controls, in addition to the common <see cref="VisualStateManager.CommonStates">VisualStateManager.CommonStates</see>.
/// </summary>
public abstract class MaterialInputCommonStates : VisualStateManager.CommonStates
{
    /// <summary>
    /// Visual state applied when the input has an error and is not focused.
    /// </summary>
    public const string Error = "Error";

    /// <summary>
    /// Visual state applied when the input has an error and is focused.
    /// </summary>
    public const string ErrorFocused = "ErrorFocused";
}

internal class HalfHeightToMarginConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double height)
        {
            return new Thickness(0, (height / 2) + 1, 0, 0);
        }
        return new Thickness(0);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}