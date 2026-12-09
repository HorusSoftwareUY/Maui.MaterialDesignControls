using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Behaviors;
using HorusStudio.Maui.MaterialDesignControls.Converters;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines the <see cref="MaterialChip">chip</see> types.
/// </summary>
public enum MaterialChipType
{
    /// <summary>Filter chips: they can be selected and deselected.</summary>
    Filter,
    /// <summary>Assist, input and suggestion chips.</summary>
    Normal
}

/// <summary>
/// Chips help people enter information, make selections, filter content, or trigger actions and follow Material Design Guidelines. <see href="https://m3.material.io/components/chips/overview">See more.</see>
/// </summary>
/// <remarks>The <see href="horusstudio.maui.materialdesigncontrols.materialviewgroup.md">MaterialViewGroup</see> class allows grouping chips, providing control over the selection type (Single or Multiple), item selection through bindings, and commands that trigger when the selection changes.</remarks>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialChip.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialChip
///        Type="Normal"
///        LeadingIcon="plus.png"
///        Text="Suggestion both"
///        TrailingIcon="horus_logo.png"/&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var chip = new MaterialChip
/// {
///     Type = MaterialChipType.Normal,
///     LeadingIcon = "plus.png",
///     Text = "Suggestion both",
///     TrailingIcon = "horus_logo.png"
/// };
///</code>
///
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/ChipsPage.xaml)
/// 
/// </example>
/// <todoList>
/// * The Selected property in Appium is not supported when using the AutomationId of this control.
/// </todoList>
public class MaterialChip : ContentView, ITouchableView, IGroupableView
{
    #region Attributes

    private const MaterialChipType DefaultChipType = MaterialChipType.Normal;
    private const bool DefaultIsSelected = false;
    private const bool DefaultIsEnabled = true;
    private static readonly CornerRadius DefaultCornerRadius = new CornerRadius(8);
    private static readonly Thickness DefaultPadding = new Thickness(16, 0);
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;
    private static readonly ImageSource DefaultLeadingIcon = null!;
    private static readonly ImageSource DefaultTrailingIcon = null!;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultIconTintColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary }.GetValueForCurrentTheme<Color>();
    private static readonly double DefaultIconSize = 18;
    private static readonly string DefaultText = string.Empty;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.LabelLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBackgroundColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerLow, Dark = MaterialDarkTheme.SurfaceContainerLow }.GetValueForCurrentTheme<Color>();
    private const double DefaultBorderWidth = 1;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBorderColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Outline, Dark = MaterialDarkTheme.Outline }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultShadow = _ => MaterialElevation.Level1;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultShadowColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Shadow, Dark = MaterialDarkTheme.Shadow }.GetValueForCurrentTheme<Color>();

    #endregion Attributes

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Type">Type</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialChipType), typeof(MaterialChip), defaultValue: DefaultChipType);

    /// <summary>
    /// The backing store for the <see cref="Command">Command</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MaterialChip));
    
    /// <summary>
    /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialChip));
    
    /// <summary>
    /// The backing store for the <see cref="IsSelected">IsSelected</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsSelectedProperty = BindableProperty.Create(nameof(IsSelected), typeof(bool), typeof(MaterialChip), defaultValue: DefaultIsSelected, defaultBindingMode: BindingMode.TwoWay, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialChip self)
        {
            self.UpdatePadding();
            self.SetState();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public static readonly new BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(MaterialChip), defaultValue: DefaultIsEnabled, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialChip self)
        {
            self.SetState();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Padding">Padding</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty PaddingProperty = BindableProperty.Create(nameof(Padding), typeof(Thickness), typeof(MaterialChip), defaultValue: DefaultPadding);

    /// <summary>
    /// The backing store for the <see cref="CornerRadius">CornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(nameof(CornerRadius), typeof(CornerRadius), typeof(MaterialChip), defaultValue: DefaultCornerRadius);

    /// <summary>
    /// The backing store for the <see cref="LeadingIcon">LeadingIcon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(nameof(LeadingIcon), typeof(ImageSource), typeof(MaterialChip), defaultValue: DefaultLeadingIcon, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialChip self)
        {
            self.UpdatePadding();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="TrailingIcon">TrailingIcon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconProperty = BindableProperty.Create(nameof(TrailingIcon), typeof(ImageSource), typeof(MaterialChip), defaultValue: DefaultTrailingIcon, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialChip self)
        {
            self.UpdatePadding();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialChip), defaultValue: DefaultText);

    /// <summary>
    /// The backing store for the <see cref="TextColor">TextColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialChip), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialChip), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public static readonly new BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultBackgroundColor);

    /// <summary>
    /// The backing store for the <see cref="BorderWidth">BorderWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderWidthProperty = BindableProperty.Create(nameof(BorderWidth), typeof(double), typeof(MaterialChip), defaultValue: DefaultBorderWidth);

    /// <summary>
    /// The backing store for the <see cref="BorderColor">BorderColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultBorderColor);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialChip), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialChip));

    /// <summary>
    /// The backing store for the <see cref="LeadingIconTintColor">LeadingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconTintColorProperty = BindableProperty.Create(nameof(LeadingIconTintColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="ApplyLeadingIconTintColor">ApplyLeadingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ApplyLeadingIconTintColorProperty = BindableProperty.Create(nameof(ApplyLeadingIconTintColor), typeof(bool), typeof(MaterialChip), defaultValue: true);
    
    /// <summary>
    /// The backing store for the <see cref="LeadingIconSize">LeadingIconSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LeadingIconSizeProperty = BindableProperty.Create(nameof(LeadingIconSize), typeof(double), typeof(MaterialChip), defaultValue: DefaultIconSize);

    /// <summary>
    /// The backing store for the <see cref="TrailingIconTintColor">TrailingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconTintColorProperty = BindableProperty.Create(nameof(TrailingIconTintColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="ApplyTrailingIconTintColor">ApplyTrailingIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ApplyTrailingIconTintColorProperty = BindableProperty.Create(nameof(ApplyTrailingIconTintColor), typeof(bool), typeof(MaterialChip), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="TrailingIconSize">TrailingIconSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TrailingIconSizeProperty = BindableProperty.Create(nameof(TrailingIconSize), typeof(double), typeof(MaterialChip), defaultValue: DefaultIconSize);
    
    /// <summary>
    /// The backing store for the <see cref="ShadowColor">ShadowColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ShadowColorProperty = BindableProperty.Create(nameof(ShadowColor), typeof(Color), typeof(MaterialChip), defaultValueCreator: DefaultShadowColor);

    /// <summary>
    /// The backing store for the <see cref="Shadow">Shadow</see> bindable property.
    /// </summary>
    public static readonly new BindableProperty ShadowProperty = BindableProperty.Create(nameof(Shadow), typeof(Shadow), typeof(MaterialChip), defaultValueCreator: DefaultShadow);
    
    /// <summary>
    /// The backing store for the <see cref="Value">Value</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(nameof(Value), typeof(object), typeof(MaterialChip), defaultValue: null, propertyChanged: (bindableObject, oldValue, newValue) => 
    { 
        if(bindableObject is MaterialChip self)
        {
            self.GroupableViewPropertyChanged?.Invoke(self, new GroupableViewPropertyChangedEventArgs(nameof(Value), oldValue, newValue));
        }
    });
    
    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialChip), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Gets or sets the chip type.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialChipType.Normal">MaterialChipType.Normal</see>
    /// </default>
    /// <remarks>
    /// <para>Normal: Help narrow a user’s intent by presenting dynamically generated suggestions, such as possible responses.</para>
    /// <para>Filter: Use tags or descriptive words to filter content. They can be a good alternative to segmented buttons or checkboxes when viewing a list or search results.</para>
    /// </remarks>
    public MaterialChipType Type
    {
        get => (MaterialChipType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="ICommand">command</see> to invoke when the chip is tapped.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>This property is used to associate a command with an instance of a chip. This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.
    /// <para>The command runs when the finger is lifted inside the chip, and only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>.
    /// Its parameter is <see cref="CommandParameter">CommandParameter</see> if set; otherwise, the value of <see cref="IsSelected">IsSelected</see>.</para>
    /// </remarks>
    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the parameter to pass to the <see cref="Command">Command</see> property.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>When it is <see langword="null"/>, the value of <see cref="IsSelected">IsSelected</see> is passed to the command instead.</remarks>
    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the chip is selected (Filter type only).
    /// Inherited from <see cref="IGroupableView.IsSelected">IGroupableView.IsSelected</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="false">False</see>
    /// </default>
    public bool IsSelected
    {
        get => (bool)GetValue(IsSelectedProperty);
        set => SetValue(IsSelectedProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the chip is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public new bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Thickness">padding</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Thickness(16,0)
    /// </default>
    public new Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="CornerRadius">corner radius</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// CornerRadius(8)
    /// </default>
    public CornerRadius CornerRadius
    {
        get => (CornerRadius)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets a leading icon for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public ImageSource LeadingIcon
    {
        get => (ImageSource)GetValue(LeadingIconProperty);
        set => SetValue(LeadingIconProperty, value);
    }

    /// <summary>
    /// Gets or sets a trailing icon for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public ImageSource TrailingIcon
    {
        get => (ImageSource)GetValue(TrailingIconProperty);
        set => SetValue(TrailingIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the text for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="string.Empty">string.Empty</see>
    /// </default>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set
        {
            SetValue(TextProperty, value);
            OnPropertyChanged(nameof(Value));
        } 
    }

    /// <summary>
    /// Gets or sets the text <see cref="Color">color</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark = <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
    /// </default>
    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the chip.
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
    /// Gets or sets the font size for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.LabelLarge">MaterialFontSize.LabelLarge</see> / Tablet: 17 - Phone: 14
    /// </default>
    [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the background <see cref="Color">color</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.SurfaceContainerLow">MaterialLightTheme.SurfaceContainerLow</see> - Dark = <see cref="MaterialDarkTheme.SurfaceContainerLow">MaterialDarkTheme.SurfaceContainerLow</see>
    /// </default>
    public new Color BackgroundColor
    {
        get => (Color)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the border width for the chip, in device-independent units.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 1
    /// </default>
    /// <remarks>Set this value to a non-zero value in order to have a visible border.</remarks>
    public double BorderWidth
    {
        get => (double)GetValue(BorderWidthProperty);
        set => SetValue(BorderWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the border <see cref="Color">color</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.Outline">MaterialLightTheme.Outline</see> - Dark = <see cref="MaterialDarkTheme.Outline">MaterialDarkTheme.Outline</see>
    /// </default>
    /// <remarks>This property has no effect if <see cref="BorderWidth">BorderWidth</see> is set to 0.</remarks>
    public Color BorderColor
    {
        get => (Color)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the tint <see cref="Color">color</see> for the chip's leading icon.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark = <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color LeadingIconTintColor
    {
        get => (Color)GetValue(LeadingIconTintColorProperty);
        set => SetValue(LeadingIconTintColorProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the leading icon uses the <see cref="LeadingIconTintColor">tint color</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool ApplyLeadingIconTintColor
    {
        get => (bool)GetValue(ApplyLeadingIconTintColorProperty);
        set => SetValue(ApplyLeadingIconTintColorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the leading icon size.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 18
    /// </default>
    public double LeadingIconSize
    {
        get => (double)GetValue(LeadingIconSizeProperty);
        set => SetValue(LeadingIconSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the tint <see cref="Color">color</see> for the chip's trailing icon.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark = <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color TrailingIconTintColor
    {
        get => (Color)GetValue(TrailingIconTintColorProperty);
        set => SetValue(TrailingIconTintColorProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the trailing icon uses the <see cref="TrailingIconTintColor">tint color</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool ApplyTrailingIconTintColor
    {
        get => (bool)GetValue(ApplyTrailingIconTintColorProperty);
        set => SetValue(ApplyTrailingIconTintColorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the trailing icon size.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 18
    /// </default>
    public double TrailingIconSize
    {
        get => (double)GetValue(TrailingIconSizeProperty);
        set => SetValue(TrailingIconSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow <see cref="Color">color</see> for the chip.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light = <see cref="MaterialLightTheme.Shadow">MaterialLightTheme.Shadow</see> - Dark = <see cref="MaterialDarkTheme.Shadow">MaterialDarkTheme.Shadow</see>
    /// </default>
    public Color ShadowColor
    {
        get => (Color)GetValue(ShadowColorProperty);
        set => SetValue(ShadowColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow effect cast by the element.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialElevation.Level1">MaterialElevation.Level1</see>
    /// </default>
    public new Shadow Shadow
    {
        get => (Shadow)GetValue(ShadowProperty);
        set => SetValue(ShadowProperty, value);
    }

    /// <summary>
    /// Gets or sets an animation to be executed when the chip is touched.
    /// Inherited from <see cref="ITouchableView.TouchAnimationType">ITouchableView.TouchAnimationType</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see>
    /// </default>
    public TouchAnimationTypes TouchAnimationType
    {
        get => (TouchAnimationTypes)GetValue(TouchAnimationTypeProperty);
        set => SetValue(TouchAnimationTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets a custom animation to be executed when the chip is touched.
    /// Inherited from <see cref="ITouchableView.TouchAnimation">ITouchableView.TouchAnimation</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public ITouchAnimation TouchAnimation
    {
        get => (ITouchAnimation)GetValue(TouchAnimationProperty);
        set => SetValue(TouchAnimationProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value for the chip.
    /// Inherited from <see cref="IGroupableView.Value">IGroupableView.Value</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialChip.Text">MaterialChip.Text</see>
    /// </default>
    /// <remarks>If a value is not explicitly set, the control will use the <see cref="MaterialChip.Text">Text</see> property if set or the <see cref="Element.Id">Id</see> property as its default.</remarks>
    public object Value
    {
        get => GetValue(ValueProperty) ?? (!string.IsNullOrEmpty(Text) ? Text : Id);
        set => SetValue(ValueProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    ///
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The chip's container uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The chip's text label uses the identifier "{AutomationId}_Text".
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

    private EventHandler? _clicked;
    private EventHandler<TouchEventArgs>? _touch;
    private readonly Lock _objectLock = new();

    /// <inheritdoc />
    public event EventHandler<GroupableViewPropertyChangedEventArgs>? GroupableViewPropertyChanged;
    
    /// <summary>
    /// Occurs once when the chip is tapped, that is, when the finger is lifted inside the chip without scrolling.
    /// </summary>
    /// <remarks>The sender is the chip and the event arguments are an <see cref="IsSelectedEventArgs">IsSelectedEventArgs</see> instance with the chip's <see cref="IsSelected">IsSelected</see> value.</remarks>
    public event EventHandler? Clicked
    {
        add
        {
            // Only the chip raises Clicked (with IsSelectedEventArgs). Forwarding the handler to the
            // inner card too made every tap raise it twice, the first time with the card as sender.
            lock (_objectLock)
            {
                _clicked += value;
            }
        }
        remove
        {
            lock (_objectLock)
            {
                _clicked -= value;
            }
        }
    }
    
    /// <summary>
    /// Occurs when the chip is touched. The sender is the chip.
    /// </summary>
    public event EventHandler<TouchEventArgs>? Touch
    {
        add
        {
            // Raised by the chip itself from InternalTouchHandler, so the sender is the chip, not the inner card.
            lock (_objectLock)
            {
                _touch += value;
            }
        }
        remove
        {
            lock (_objectLock)
            {
                _touch -= value;
            }
        }
    }

    /// <inheritdoc />
    public void OnTouch(TouchEventType gestureType)
    {
        TouchAnimationManager.Animate(this, gestureType);

        if (gestureType == TouchEventType.Released)
        {
            if (Command != null)
            {
                if (CommandParameter != null && Command.CanExecute(CommandParameter))
                {
                    Command.Execute(CommandParameter);
                }
                else if (CommandParameter == null && Command.CanExecute(IsSelected))
                {
                    Command.Execute(IsSelected);
                }
            }
            
            _clicked?.Invoke(this, new IsSelectedEventArgs(IsSelected));
        }
    }
    
    /// <summary>
    /// Handles the touch events of the chip's internal container: raises <see cref="Touch">Touch</see>, toggles the selection of Filter chips and runs the touch animation.
    /// </summary>
    /// <param name="sender">The internal container that was touched.</param>
    /// <param name="e">The touch event data.</param>
    protected virtual void InternalTouchHandler(object? sender, TouchEventArgs e)
    {
        if (!IsEnabled)
        {
            // A chip disabled while pressed must still come back from the press animation (the manager skips the
            // press animation when disabled, and a release without a press does nothing).
            TouchAnimationManager.Animate(this, e.TouchEventType);
            return;
        }

        _touch?.Invoke(this, e);

        switch (e.TouchEventType)
        {
            case TouchEventType.Pressed:
                OnTouch(TouchEventType.Pressed);
                break;
            case TouchEventType.Released:
                if (Type == MaterialChipType.Normal)
                {
                    VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Normal);
                }
                else if (GroupableViewPropertyChanged != null)
                {
                    GroupableViewPropertyChanged.Invoke(this, new GroupableViewPropertyChangedEventArgs(nameof(IsSelected), IsSelected, !IsSelected));
                }
                else
                {
                    IsSelected = !IsSelected;
                }

                OnTouch(TouchEventType.Released);
                break;
            default:
                TouchAnimationManager.Animate(this, TouchEventType.Released);
                break;
        }
    }

    #endregion Events

    #region Layout

    private MaterialCard _container = null!;
    private HorizontalStackLayout _hStack = null!;
    private MaterialLabel _textLabel = null!;
    private Image _leadingIcon = null!;
    private Image _trailingIcon = null!;

    #endregion Layout

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialChip">MaterialChip</see> class.
    /// </summary>
    public MaterialChip()
    {
        CreateLayout();
    }

    #endregion Constructors

    #region Methods

    private void CreateLayout(bool toGroup = false)
    {
        _container = new MaterialCard
        {
            MinimumHeightRequest = 32,
            Type = MaterialCardType.Custom
        };

        if (!toGroup)
        {
            HorizontalOptions = LayoutOptions.Center;
            VerticalOptions = LayoutOptions.Center;
            _container.HorizontalOptions = HorizontalOptions;
            _container.VerticalOptions = VerticalOptions;
        }

        _leadingIcon = new Image
        {
            Margin = new Thickness(0, 0, 8, 0),
            Aspect = Aspect.AspectFit,
            IsVisible = false
        };

        var leadingIconTintColor = new IconTintColorBehavior();
        leadingIconTintColor.SetBinding(IconTintColorBehavior.TintColorProperty, new Binding(nameof(LeadingIconTintColor), source: this));
        leadingIconTintColor.SetBinding(IconTintColorBehavior.IsEnabledProperty, new Binding(nameof(ApplyLeadingIconTintColor), source: this));
        _leadingIcon.Behaviors.Add(leadingIconTintColor);

        _textLabel = new MaterialLabel
        {
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalTextAlignment = TextAlignment.Start,
            BackgroundColor = Colors.Transparent,
            Margin = new Thickness(0),
            LineBreakMode = LineBreakMode.TailTruncation
        };

        _trailingIcon = new Image
        {
            Margin = new Thickness(8, 0, 0, 0),
            Aspect = Aspect.AspectFit,
            IsVisible = false
        };

        var trailingIconTintColor = new IconTintColorBehavior();
        trailingIconTintColor.SetBinding(IconTintColorBehavior.TintColorProperty, new Binding(nameof(TrailingIconTintColor), source: this));
        trailingIconTintColor.SetBinding(IconTintColorBehavior.IsEnabledProperty, new Binding(nameof(ApplyTrailingIconTintColor), source: this));
        _trailingIcon.Behaviors.Add(trailingIconTintColor);

        _hStack = new HorizontalStackLayout
        {
            _leadingIcon,
            _textLabel,
            _trailingIcon
        };

        _hStack.HorizontalOptions = LayoutOptions.Center;
        _hStack.VerticalOptions = LayoutOptions.Center;
        _hStack.Spacing = 0;

        _textLabel.SetBinding(Label.TextProperty, new Binding(nameof(Text), source: this));
        _textLabel.SetBinding(Label.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _textLabel.SetBinding(Label.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _textLabel.SetBinding(Label.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _textLabel.SetBinding(Label.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "Text"));

        _container.SetBinding(MaterialCard.PaddingProperty, new Binding(nameof(Padding), source: this));
        _container.SetBinding(MaterialCard.CornerRadiusProperty, new Binding(nameof(CornerRadius), source: this));
        _container.SetBinding(MaterialCard.BackgroundColorProperty, new Binding(nameof(BackgroundColor), source: this));
        _container.SetBinding(MaterialCard.HeightRequestProperty, new Binding(nameof(HeightRequest), source: this));
        _container.SetBinding(MaterialCard.WidthRequestProperty, new Binding(nameof(WidthRequest), source: this));
        _container.SetBinding(MaterialCard.StrokeThicknessProperty, new Binding(nameof(BorderWidth), source: this));
        _container.SetBinding(MaterialCard.StrokeProperty, new Binding(nameof(BorderColor), source: this));
        _container.SetBinding(MaterialCard.ShadowProperty, new Binding(nameof(Shadow), source: this));
        _container.SetBinding(MaterialCard.ShadowColorProperty, new Binding(nameof(ShadowColor), source: this));
        _container.SetBinding(MaterialCard.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _container.SetBinding(MaterialCard.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        _leadingIcon.SetBinding(Image.SourceProperty, new Binding(nameof(LeadingIcon), source: this));
        _leadingIcon.SetBinding(Image.WidthRequestProperty, new Binding(nameof(LeadingIconSize), source: this));
        _leadingIcon.SetBinding(Image.HeightRequestProperty, new Binding(nameof(LeadingIconSize), source: this));
        
        _trailingIcon.SetBinding(Image.SourceProperty, new Binding(nameof(TrailingIcon), source: this));
        _trailingIcon.SetBinding(Image.WidthRequestProperty, new Binding(nameof(TrailingIconSize), source: this));
        _trailingIcon.SetBinding(Image.HeightRequestProperty, new Binding(nameof(TrailingIconSize), source: this));
        
        _container.Touch += InternalTouchHandler;

        _container.Content = _hStack;
        Content = _container;
    }
    
    #endregion Methods

    #region Setters

    private void SetState()
    {
        if (!IsEnabled)
        {
            VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Disabled);
            return;
        }
        
        VisualStateManager.GoToState(this, IsSelected ? VisualStateManager.CommonStates.Selected : VisualStateManager.CommonStates.Normal);
    }

    private void UpdatePadding()
    {
        var hasLeadingIcon = LeadingIcon is { IsEmpty: false };
        var hasTrailingIcon = TrailingIcon is { IsEmpty: false };

        _container.Padding = new Thickness(hasLeadingIcon ? 8 : 16, 0, hasTrailingIcon ? 8 : 16, 0);
        _leadingIcon.IsVisible = hasLeadingIcon;
        _trailingIcon.IsVisible = hasTrailingIcon;
    }

    #endregion Setters

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialChipStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}