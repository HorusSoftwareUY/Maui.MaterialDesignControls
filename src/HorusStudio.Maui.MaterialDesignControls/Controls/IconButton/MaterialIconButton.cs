using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Behaviors;
using HorusStudio.Maui.MaterialDesignControls.Converters;
using HorusStudio.Maui.MaterialDesignControls.Utils;
using Microsoft.Maui.Controls.Shapes;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines <see cref="MaterialIconButton">MaterialIconButton</see> types.
/// </summary>
public enum MaterialIconButtonType
{
    /// <summary>Filled icon button.</summary>
    Filled,
    /// <summary>Filled tonal icon button.</summary>
    Tonal,
    /// <summary>Outlined icon button.</summary>
    Outlined,
    /// <summary>Standard icon button.</summary>
    Standard,
    /// <summary>Custom icon button.</summary>
    Custom
}

/// <summary>
/// Icon buttons react to touch events and follow Material Design Guidelines. <see href="https://m3.material.io/components/icon-buttons/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialIconButton.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialIconButton
///         Type="Standard"
///         ImageSource="settings.png"
///         Command="{Binding MaterialIconButton4Command}"
///         CommandParameter="Standard icon button clicked!"
///         IsBusy="{Binding MaterialIconButton4Command.IsRunning}"/&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var iconButton = new MaterialIconButton()
/// {
///     Type = MaterialIconButtonType.Standard,
///     ImageSource = "Standard.png"
/// };
///</code>
///
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/IconButtonPage.xaml)
///
/// </example>
/// <todoList>
/// * Shadow doesn't react to VisualStateManager changes.
/// * Add default Material behavior for pressed state on default styles (v2).
/// </todoList>
public class MaterialIconButton : ContentView, ITouchableView
{
    #region Attributes

    private const MaterialIconButtonType DefaultButtonType = MaterialIconButtonType.Standard;
    private static readonly Color? DefaultIconTintColor = default;
    private static readonly Brush? DefaultBackground = ContentView.BackgroundProperty.DefaultValue as Brush;
    private static readonly Color DefaultBackgroundColor =  Color.FromRgba(1,1,1,.01);
    private const double DefaultBorderWidth = 0;
    private static readonly Color DefaultBorderColor =  Color.FromRgba(1,1,1,.01);
    private const int DefaultCornerRadius = 20;
    private const double DefaultHeightRequest = 40;
    private const double DefaultWidthRequest = 40;
    private static readonly Thickness DefaultPadding = new(8);
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBusyIndicatorColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary };
    private const double DefaultBusyIndicatorSize = 24;
    private static readonly Shadow DefaultShadow = null!;
    private static readonly ImageSource? DefaultImageSource = Image.SourceProperty.DefaultValue as ImageSource;

    private readonly Dictionary<MaterialIconButtonType, object> _backgroundColors = new()
    {
        { MaterialIconButtonType.Filled, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } },
        { MaterialIconButtonType.Tonal, new AppThemeBindingExtension { Light = MaterialLightTheme.SecondaryContainer, Dark = MaterialDarkTheme.SecondaryContainer } },
        { MaterialIconButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } }
    };

    private readonly Dictionary<MaterialIconButtonType, object> _iconColors = new()
    {
        { MaterialIconButtonType.Filled, new AppThemeBindingExtension { Light = MaterialLightTheme.OnPrimary, Dark = MaterialDarkTheme.OnPrimary } },
        { MaterialIconButtonType.Tonal, new AppThemeBindingExtension { Light = MaterialLightTheme.OnSecondaryContainer, Dark = MaterialDarkTheme.OnSecondaryContainer } },
        { MaterialIconButtonType.Outlined, new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant } },
        { MaterialIconButtonType.Standard, new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant } },
        { MaterialIconButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.OnPrimary, Dark = MaterialDarkTheme.OnPrimary } }
    };

    private readonly Dictionary<MaterialIconButtonType, Shadow> _shadows = new()
    {
        { MaterialIconButtonType.Custom, MaterialElevation.Level1 }
    };

    private readonly Dictionary<MaterialIconButtonType, object> _borderColors = new()
    {
        { MaterialIconButtonType.Outlined, new AppThemeBindingExtension { Light = MaterialLightTheme.Outline, Dark = MaterialDarkTheme.Outline } },
        { MaterialIconButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.Outline, Dark = MaterialDarkTheme.Outline } }
    };

    private readonly Dictionary<MaterialIconButtonType, double> _borderWidths = new()
    {
        { MaterialIconButtonType.Outlined, 1 },
        { MaterialIconButtonType.Custom, 1 }
    };

    #endregion Attributes

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Type">Type</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialIconButtonType), typeof(MaterialIconButton), defaultValue: DefaultButtonType, propertyChanged: (bindable, oldValue, newValue) =>
    {
        if (bindable is MaterialIconButton self)
        {
            if (Enum.IsDefined(typeof(MaterialIconButtonType), oldValue) &&
                Enum.IsDefined(typeof(MaterialIconButtonType), newValue) &&
                (MaterialIconButtonType)oldValue != (MaterialIconButtonType)newValue)
            {
                self.UpdateLayoutAfterTypeChanged((MaterialIconButtonType)newValue);
            }
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Command">Command</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MaterialIconButton));

    /// <summary>
    /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialIconButton));

    /// <summary>
    /// The backing store for the <see cref="IconTintColor">IconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconTintColorProperty = BindableProperty.Create(nameof(IconTintColor), typeof(Color), typeof(MaterialIconButton), defaultValue: DefaultIconTintColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetIconTintColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="InternalIconTintColor">InternalIconTintColor</see> bindable property.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    internal static readonly BindableProperty InternalIconTintColorProperty = BindableProperty.Create(nameof(InternalIconTintColor), typeof(Color), typeof(MaterialIconButton), defaultValue: DefaultIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="ApplyIconTintColor">ApplyIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ApplyIconTintColorProperty = BindableProperty.Create(nameof(ApplyIconTintColor), typeof(bool), typeof(MaterialIconButton), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="Background">Background</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundProperty = BindableProperty.Create(nameof(Background), typeof(Brush), typeof(MaterialIconButton), defaultValue: DefaultBackground, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetBackground(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialIconButton), defaultValue: DefaultBackgroundColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetBackgroundColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BorderWidth">BorderWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderWidthProperty = BindableProperty.Create(nameof(BorderWidth), typeof(double), typeof(MaterialIconButton), defaultValue: DefaultBorderWidth, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetBorderWidth(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BorderColor">BorderColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(MaterialIconButton), defaultValue: DefaultBorderColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetBorderColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="CornerRadius">CornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(nameof(CornerRadius), typeof(int), typeof(MaterialIconButton), defaultValue: DefaultCornerRadius);

    /// <summary>
    /// The backing store for the <see cref="ImageSource">ImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ImageSourceProperty = BindableProperty.Create(nameof(ImageSource), typeof(ImageSource), typeof(MaterialIconButton), defaultValue: DefaultImageSource);

    /// <summary>
    /// The backing store for the <see cref="Padding">Padding</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty PaddingProperty = BindableProperty.Create(nameof(Padding), typeof(Thickness), typeof(MaterialIconButton), defaultValue: DefaultPadding);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialIconButton), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialIconButton));

    /// <summary>
    /// The backing store for the <see cref="HeightRequest">HeightRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty HeightRequestProperty = BindableProperty.Create(nameof(HeightRequest), typeof(double), typeof(MaterialIconButton), defaultValue: DefaultHeightRequest);

    /// <summary>
    /// The backing store for the <see cref="WidthRequest">WidthRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty WidthRequestProperty = BindableProperty.Create(nameof(WidthRequest), typeof(double), typeof(MaterialIconButton), defaultValue: DefaultWidthRequest);

    /// <summary>
    /// The backing store for the <see cref="IsBusy">IsBusy</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(nameof(IsBusy), typeof(bool), typeof(MaterialIconButton), defaultValue: false, propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialIconButton self && self._border != null)
        {
            self._border.IsVisible = !(bool)newValue;
            self._activityIndicatorContainer.IsVisible = !self._border.IsVisible;
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BusyIndicatorColor">BusyIndicatorColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BusyIndicatorColorProperty = BindableProperty.Create(nameof(BusyIndicatorColor), typeof(Color), typeof(MaterialIconButton), defaultValueCreator: DefaultBusyIndicatorColor);

    /// <summary>
    /// The backing store for the <see cref="BusyIndicatorSize">BusyIndicatorSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BusyIndicatorSizeProperty = BindableProperty.Create(nameof(BusyIndicatorSize), typeof(double), typeof(MaterialIconButton), defaultValue: DefaultBusyIndicatorSize);

    /// <summary>
    /// The backing store for the <see cref="CustomBusyIndicator">CustomBusyIndicator</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CustomBusyIndicatorProperty = BindableProperty.Create(nameof(CustomBusyIndicator), typeof(View), typeof(MaterialIconButton), propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialIconButton self)
        {
            if (self._activityIndicatorContainer.Children.Count > 0)
            {
                self._activityIndicatorContainer.Children.Clear();
            }

            self._internalActivityIndicator = newValue as View ?? self._activityIndicator;
            self._internalActivityIndicator.HorizontalOptions = LayoutOptions.Center;
            self._internalActivityIndicator.VerticalOptions = LayoutOptions.Center;

            self._activityIndicatorContainer.Add(self._internalActivityIndicator);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Shadow">Shadow</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty ShadowProperty = BindableProperty.Create(nameof(Shadow), typeof(Shadow), typeof(MaterialIconButton), defaultValue: DefaultShadow, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialIconButton self)
        {
            self.SetShadow(self.Type);
        }
    });
    
    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialIconButton), null);

    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Gets or sets the button <see cref="MaterialIconButtonType">type</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialIconButtonType.Standard">MaterialIconButtonType.Standard</see>
    /// </default>
    public MaterialIconButtonType Type
    {
        get => (MaterialIconButtonType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the icon button is tapped.
    /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>; it doesn't change <see cref="VisualElement.IsEnabled">IsEnabled</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// The command runs when the finger is lifted inside the icon button without scrolling. It doesn't run when the touch is cancelled.
    /// <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>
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
    /// <see langword="null"/>
    /// </default>
    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding for the button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Thickness">Thickness(8)</see>
    /// </default>
    public new Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets a <see cref="Brush">Brush</see> that describes the background of the button.
    /// This is a bindable property.
    /// </summary>
    public new Brush Background
    {
        get => (Brush)GetValue(BackgroundProperty);
        set => SetValue(BackgroundProperty, value);
    }

    /// <summary>
    /// Gets or sets a color that describes the background color of the button.
    /// This is a bindable property.
    /// </summary>
    public new Color BackgroundColor
    {
        get => (Color)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }

    /// <summary>
    /// Gets or sets a color that describes the border stroke color of the button.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>This property has no effect if <see cref="BorderWidth">BorderWidth</see> is set to 0.</remarks>
    public Color BorderColor
    {
        get => (Color)GetValue(BorderColorProperty);
        set => SetValue(BorderColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius for the button, in device-independent units.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 20
    /// </default>
    public int CornerRadius
    {
        get => (int)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the width of the border, in device-independent units.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>Set this value to a non-zero value in order to have a visible border.</remarks>
    public double BorderWidth
    {
        get => (double)GetValue(BorderWidthProperty);
        set => SetValue(BorderWidthProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon displayed on the button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ImageSource ImageSource
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }
 
    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the icon of the button.
    /// This is a bindable property.
    /// </summary>
    public Color IconTintColor
    {
        get => (Color)GetValue(IconTintColorProperty);
        set => SetValue(IconTintColorProperty, value);
    }

    /// <summary>
    /// This property is for internal use by the control. The <see cref="IconTintColor">IconTintColor</see> property should be used instead.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Color? InternalIconTintColor
    {
        get => (Color?)GetValue(InternalIconTintColorProperty);
        set => SetValue(InternalIconTintColorProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the icon applies the tint color.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true"/>
    /// </default>
    public bool ApplyIconTintColor
    {
        get => (bool)GetValue(ApplyIconTintColorProperty);
        set => SetValue(ApplyIconTintColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the animation to be executed when the icon button is touched.
    /// The animation runs when the icon button is pressed and reverts when it's released.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialAnimation.TouchAnimationType">MaterialAnimation.TouchAnimationType</see> (<see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see> unless configured)
    /// </default>
    public TouchAnimationTypes TouchAnimationType
    {
        get => (TouchAnimationTypes)GetValue(TouchAnimationTypeProperty);
        set => SetValue(TouchAnimationTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets a custom animation to be executed when the icon button is touched.
    /// When set, it overrides <see cref="TouchAnimationType">TouchAnimationType</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ITouchAnimation TouchAnimation
    {
        get => (ITouchAnimation)GetValue(TouchAnimationProperty);
        set => SetValue(TouchAnimationProperty, value);
    }

    /// <summary>
    /// Gets or sets the desired height override of this element.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 40
    /// </default>
    /// <remarks>
    /// <see cref="HeightRequest">HeightRequest</see> does not immediately change the Bounds of an element; setting the <see cref="HeightRequest">HeightRequest</see> will change the resulting height of the element during the next layout pass.
    /// </remarks>
    public new double HeightRequest
    {
        get => (double)GetValue(HeightRequestProperty);
        set => SetValue(HeightRequestProperty, value);
    }

    /// <summary>
    /// Gets or sets the desired width override of this element.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 40
    /// </default>
    /// <remarks>
    /// <see cref="WidthRequest">WidthRequest</see> does not immediately change the Bounds of an element; setting the <see cref="WidthRequest">WidthRequest</see> will change the resulting width of the element during the next layout pass.
    /// </remarks>
    public new double WidthRequest
    {
        get => (double)GetValue(WidthRequestProperty);
        set => SetValue(WidthRequestProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the button is in a busy state (for example, while its <see cref="Command">Command</see> is running).
    /// When busy, the button is replaced by the busy indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="false"/>
    /// </default>
    public bool IsBusy
    {
        get => (bool)GetValue(IsBusyProperty);
        set => SetValue(IsBusyProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the busy indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color BusyIndicatorColor
    {
        get => (Color)GetValue(BusyIndicatorColorProperty);
        set => SetValue(BusyIndicatorColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the size for the busy indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 24
    /// </default>
    public double BusyIndicatorSize
    {
        get => (double)GetValue(BusyIndicatorSizeProperty);
        set => SetValue(BusyIndicatorSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets a custom <see cref="View">View</see> for the busy indicator.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public View? CustomBusyIndicator
    {
        get => (View?)GetValue(CustomBusyIndicatorProperty);
        set => SetValue(CustomBusyIndicatorProperty, value);
    }

    /// <summary>
    /// Gets or sets the shadow effect cast by the element.
    /// This is a bindable property.
    /// </summary>
    public new Shadow Shadow
    {
        get => (Shadow)GetValue(ShadowProperty);
        set => SetValue(ShadowProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    /// 
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The <see cref="Image">Image</see> control uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The icon button's busy indicator uses the identifier "{AutomationId}_BusyIndicator".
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
    private EventHandler? _pressed;
    private EventHandler? _released;
    private EventHandler<TouchEventArgs>? _touch;
    private readonly object _objectLock = new();

    /// <summary>
    /// Occurs when the icon button is tapped: the finger is lifted inside the icon button without scrolling.
    /// It's raised after <see cref="Command">Command</see> runs, together with <see cref="Released">Released</see>.
    /// </summary>
    public event EventHandler Clicked
    {
        add
        {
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
    /// Occurs when the icon button is pressed.
    /// </summary>
    public event EventHandler Pressed
    {
        add
        {
            lock (_objectLock)
            {
                _pressed += value;
            }
        }
        remove
        {
            lock (_objectLock)
            {
                _pressed -= value;
            }
        }
    }

    /// <summary>
    /// Occurs when the icon button is released: the finger is lifted inside the icon button without scrolling.
    /// It's raised after <see cref="Command">Command</see> runs, together with <see cref="Clicked">Clicked</see>. A cancelled touch doesn't raise it.
    /// </summary>
    public event EventHandler Released
    {
        add
        {
            lock (_objectLock)
            {
                _released += value;
            }
        }
        remove
        {
            lock (_objectLock)
            {
                _released -= value;
            }
        }
    }
    
    /// <summary>
    /// Occurs when the icon button is touched: pressed, released, cancelled or ignored.
    /// </summary>
    public event EventHandler<TouchEventArgs>? Touch
    {
        add
        {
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

    #endregion Events

    #region Layout

    private Grid _mainLayout = null!;
    private Border? _border = null!;
    private Image _image = null!;
    private MaterialProgressIndicator _activityIndicator = null!;
    private View _internalActivityIndicator = null!;
    private Grid _activityIndicatorContainer = null!;

    #endregion Layout

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialIconButton">MaterialIconButton</see> class.
    /// </summary>
    public MaterialIconButton()
    {
        this.SetAppTheme(BusyIndicatorColorProperty, ((AppThemeBindingExtension)DefaultBusyIndicatorColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultBusyIndicatorColor.Invoke(this)).Dark);

        CreateLayout();
        if (Type == DefaultButtonType)
        {
            UpdateLayoutAfterTypeChanged(Type);
        }
    }

    private void CreateLayout()
    {
        Shadow = DefaultShadow;
        
        // Icon
        _image = new()
        {
            Aspect = Aspect.AspectFit
        };

        _image.Loaded += async (s, e) => await ImageLoaded(s as Image);
        _image.SetBinding(Image.SourceProperty, new Binding(nameof(ImageSource), source: this));
        _image.SetBinding(Image.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        var iconTintColor = new IconTintColorBehavior();
        iconTintColor.SetBinding(IconTintColorBehavior.TintColorProperty, new Binding(nameof(InternalIconTintColor), source: this));
        iconTintColor.SetBinding(IconTintColorBehavior.IsEnabledProperty, new Binding(nameof(ApplyIconTintColor), source: this));
        _image.Behaviors.Add(iconTintColor);

        // Container
        var shape = new RoundRectangle();
        shape.SetBinding(RoundRectangle.CornerRadiusProperty, new Binding(nameof(CornerRadius), source: this));

        _border = new()
        {
            Background = Background,
            BackgroundColor = BackgroundColor,
            StrokeThickness = BorderWidth,
            Stroke = BorderColor,
            Padding = Padding,
            Shadow = Shadow,
            StrokeShape = shape,
            Content = _image
        };

        _border.SetBinding(Border.PaddingProperty, new Binding(nameof(Padding), source: this));
        _border.SetBinding(Border.HeightRequestProperty, new Binding(nameof(HeightRequest), source: this));
        _border.SetBinding(Border.WidthRequestProperty, new Binding(nameof(WidthRequest), source: this));
        _border.SetBinding(Border.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        Behaviors.Add(new TouchBehavior());

        // Busy indicator
        _activityIndicator = new();
        _activityIndicator.SetBinding(MaterialProgressIndicator.IsVisibleProperty, new Binding(nameof(IsBusy), source: this));
        _activityIndicator.SetBinding(MaterialProgressIndicator.IndicatorColorProperty, new Binding(nameof(BusyIndicatorColor), source: this));
        _activityIndicator.SetBinding(MaterialProgressIndicator.HeightRequestProperty, new Binding(nameof(BusyIndicatorSize), source: this));
        _activityIndicator.SetBinding(MaterialProgressIndicator.WidthRequestProperty, new Binding(nameof(BusyIndicatorSize), source: this));
        _activityIndicator.SetBinding(MaterialProgressIndicator.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "BusyIndicator"));

        _internalActivityIndicator = CustomBusyIndicator ?? _activityIndicator;
        _internalActivityIndicator.HorizontalOptions = LayoutOptions.Center;
        _internalActivityIndicator.VerticalOptions = LayoutOptions.Center;

        _activityIndicatorContainer = new Grid { _internalActivityIndicator };
        _activityIndicatorContainer.IsVisible = !_image.IsVisible;
        _activityIndicatorContainer.SetBinding(Grid.WidthRequestProperty, new Binding(nameof(Width), source: _border));


        // Main Layout
        var rowDefinition = new RowDefinition();
        rowDefinition.SetBinding(RowDefinition.HeightProperty, new Binding(nameof(HeightRequest), source: this));

        _mainLayout = new()
        {
            _border,
            _activityIndicatorContainer
        };
        _mainLayout.AddRowDefinition(rowDefinition);

        Content = _mainLayout;
    }

    private void UpdateLayoutAfterTypeChanged(MaterialIconButtonType type)
    {
        SetBackground(type);
        SetBackgroundColor(type);
        SetIconTintColor(type);
        SetBorderColor(type);
        SetBorderWidth(type);
        SetShadow(type);
    }

    private void SetBackground(MaterialIconButtonType type)
    {
        if (_border == null)
        {
            return;
        }
        
        if (_backgroundColors.TryGetValue(type, out object? background) && background != null)
        {
            if (!object.Equals(Background, DefaultBackground))
            {
                // Set by user
                _border.Background = Background;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _border.Background = DefaultBackground;
        }
    }

    private void SetBackgroundColor(MaterialIconButtonType type)
    {
        if (_border == null)
        {
            return;
        }
        
        if (_backgroundColors.TryGetValue(type, out object? background) && background != null)
        {
            if (object.Equals(BackgroundColor, DefaultBackgroundColor))
            {
                // Default Material value according to Type
                if (background is Color backgroundColor)
                {
                    _border.BackgroundColor = backgroundColor;
                }
                else if (background is AppThemeBindingExtension theme)
                {
                    _border.SetAppTheme(Border.BackgroundColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                _border.BackgroundColor = BackgroundColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _border.BackgroundColor = DefaultBackgroundColor;
        }
    }

    private void SetIconTintColor(MaterialIconButtonType type)
    {
        if (_iconColors.TryGetValue(type, out object? tint) && tint != null)
        {
            if (object.Equals(IconTintColor, DefaultIconTintColor))
            {
                // Default Material value according to Type
                if (tint is Color tintColor)
                {
                    InternalIconTintColor = tintColor;
                }
                else if (tint is AppThemeBindingExtension theme)
                {
                    this.SetAppTheme(InternalIconTintColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                InternalIconTintColor = IconTintColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            InternalIconTintColor = DefaultIconTintColor;
        }
    }

    private void SetBorderColor(MaterialIconButtonType type)
    {
        if (_border == null)
        {
            return;
        }
        
        if (_borderColors.TryGetValue(type, out object? border) && border != null)
        {
            if (BorderColor is null || BorderColor.Equals(DefaultBorderColor))
            {
                // Default Material value according to Type
                if (border is Color borderColor)
                {
                    _border.Stroke = borderColor;
                }
                else if (border is AppThemeBindingExtension theme)
                {
                    _border.SetAppTheme(Border.StrokeProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                _border.Stroke = BorderColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _border.Stroke = DefaultBorderColor;
        }
    }

    private void SetBorderWidth(MaterialIconButtonType type)
    {
        if (_border == null)
        {
            return;
        }
        
        if (_borderWidths.TryGetValue(type, out double width))
        {
            if (BorderWidth.Equals(DefaultBorderWidth))
            {
                // Default Material value according to Type
                _border.StrokeThickness = width;
            }
            else
            {
                // Set by user
                _border.StrokeThickness = BorderWidth;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _border.StrokeThickness = DefaultBorderWidth;
        }
    }

    private void SetShadow(MaterialIconButtonType type)
    {
        if (_border == null)
        {
            return;
        }
        
        if (_shadows.TryGetValue(type, out Shadow? shadow))
        {
            if (object.Equals(Shadow, DefaultShadow))
            {
                // Default Material value according to Type
                _border.Shadow = shadow;
            }
            else
            {
                // Set by user
                _border.Shadow = Shadow;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _border.Shadow = DefaultShadow;
        }
    }
    
    private async Task ImageLoaded(Image? image)
    {
        if (image?.Source is null) return;
        
        try
        {
            var res = await image.Source.GetPlatformImageAsync(image.Handler!.MauiContext!);
            if (res == null)
            {
                Logger.Debug($"Failed to load image");
            }
        }
        catch (Exception ex)
        {
            Logger.LogException($"ERROR loading image", ex, this);
        }
    }

    #region ITouchable

    /// <inheritdoc />
    public void OnTouch(TouchEventType gestureType)
    {
        Utils.Logger.Debug($"Gesture: {gestureType}");
        
        // Animate before the IsEnabled check: a control disabled while pressed must still come back from the
        // press animation. The manager skips the press animation when disabled, and a release without a press
        // does nothing.
        TouchAnimationManager.Animate(this, gestureType);
        if (!IsEnabled) return;
        
        _touch?.Invoke(this, new TouchEventArgs(gestureType));

        switch (gestureType)
        {
            case TouchEventType.Pressed:
                _pressed?.Invoke(this, EventArgs.Empty);
                VisualStateManager.GoToState(this, ButtonCommonStates.Pressed);
                break;

            case TouchEventType.Released: 
                if (Command != null && Command.CanExecute(CommandParameter))
                {
                    Command.Execute(CommandParameter);
                }
                // Released and Clicked are independent events: subscribing to one must not silence the other.
                _released?.Invoke(this, EventArgs.Empty);
                _clicked?.Invoke(this, EventArgs.Empty);

                VisualStateManager.GoToState(this, ButtonCommonStates.Normal);
                break;
            default:
                VisualStateManager.GoToState(this, ButtonCommonStates.Normal);
                break;
        }
    }

    #endregion ITouchable

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialIconButtonStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}