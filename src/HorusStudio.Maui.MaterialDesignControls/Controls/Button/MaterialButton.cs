using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Behaviors;
using HorusStudio.Maui.MaterialDesignControls.Converters;
using static Microsoft.Maui.Controls.Button;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines <see cref="MaterialButton">MaterialButton</see> types.
/// </summary>
public enum MaterialButtonType
{
    /// <summary>Elevated button.</summary>
    Elevated,
    /// <summary>Filled button.</summary>
    Filled,
    /// <summary>Filled tonal button.</summary>
    Tonal,
    /// <summary>Outlined button.</summary>
    Outlined,
    /// <summary>Text button.</summary>
    Text,
    /// <summary>Custom button.</summary>
    Custom
}

/// <summary>
/// Buttons react to touch events and follow Material Design Guidelines. <see href="https://m3.material.io/components/buttons/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialButton.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialButton
///     Type="Elevated"
///     Text="Confirm"
///     Command="{Binding ButtonCommand}"
///     IsBusy="{Binding ButtonCommand.IsRunning}"/&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var button = new MaterialButton
/// {
///     Type = MaterialButtonType.Filled,
///     Text = "Save",
///     Command = ButtonCommand,
///     IsBusy = ButtonCommand.IsRunning
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/ButtonPage.xaml)
/// 
/// </example>
/// <todoList>
/// * [iOS] IconTintColor doesn't react to VisualStateManager changes.
/// * Shadow doesn't react to VisualStateManager changes.
/// * ContentLayout is buggy.
/// * Add default Material behavior for pressed state on default styles (v2).
/// * [iOS] FontAttributes doesn't work (MAUI issue).
/// </todoList>
public class MaterialButton : ContentView, ITouchableView
{
    #region Attributes

    private static readonly MaterialButtonType DefaultButtonType = MaterialButtonType.Filled;
    private static readonly ButtonContentLayout DefaultContentLayout = new(ButtonContentLayout.ImagePosition.Left, 8);
    private static readonly Color DefaultTextColor = Color.FromRgba(1, 1, 1, .01);
    private static readonly Color? DefaultTintColor = null;
    private static readonly bool DefaultApplyIconTintColor = true;
    private static readonly Size DefaultIconSize = Size.Zero;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Medium;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.LabelLarge;
    private static readonly Brush? DefaultBackground = Button.BackgroundProperty.DefaultValue as Brush;
    private static readonly Color DefaultBackgroundColor = Color.FromRgba(1, 1, 1, .01);
    private const double DefaultBorderWidth = 0;
    private static readonly Color DefaultBorderColor = Color.FromRgba(1, 1, 1, .01);
    private const int DefaultCornerRadius = 20;
    private const double DefaultHeightRequest = 40;
    private static readonly Thickness DefaultPadding = new(24, 0);
    private static readonly Thickness DefaultLeftIconPadding = new(16, 0, 24, 0);
    private static readonly Thickness DefaultRightIconPadding = new(24, 0, 16, 0);
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBusyIndicatorColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary };
    private const double DefaultBusyIndicatorSize = 24;
    private static readonly Shadow DefaultShadow = null!;

    private readonly Dictionary<MaterialButtonType, object> _backgroundColors = new()
    {
        { MaterialButtonType.Elevated, new AppThemeBindingExtension { Light = MaterialLightTheme.SurfaceContainerLow, Dark = MaterialDarkTheme.SurfaceContainerLow } },
        { MaterialButtonType.Filled, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } },
        { MaterialButtonType.Tonal, new AppThemeBindingExtension { Light = MaterialLightTheme.SecondaryContainer, Dark = MaterialDarkTheme.SecondaryContainer } },
        { MaterialButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } }
    };

    private readonly Dictionary<MaterialButtonType, object> _textColors = new()
    {
        { MaterialButtonType.Elevated, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } },
        { MaterialButtonType.Filled, new AppThemeBindingExtension { Light = MaterialLightTheme.OnPrimary, Dark = MaterialDarkTheme.OnPrimary } },
        { MaterialButtonType.Tonal, new AppThemeBindingExtension { Light = MaterialLightTheme.OnSecondaryContainer, Dark = MaterialDarkTheme.OnSecondaryContainer } },
        { MaterialButtonType.Outlined, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } },
        { MaterialButtonType.Text, new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary } },
        { MaterialButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.OnPrimary, Dark = MaterialDarkTheme.OnPrimary } }
    };

    private readonly Dictionary<MaterialButtonType, Shadow> _shadows = new()
    {
        { MaterialButtonType.Elevated, MaterialElevation.Level1 },
        { MaterialButtonType.Custom, MaterialElevation.Level1 }
    };

    private readonly Dictionary<MaterialButtonType, object> _borderColors = new()
    {
        { MaterialButtonType.Outlined, new AppThemeBindingExtension { Light = MaterialLightTheme.Outline, Dark = MaterialDarkTheme.Outline } },
        { MaterialButtonType.Custom, new AppThemeBindingExtension { Light = MaterialLightTheme.Outline, Dark = MaterialDarkTheme.Outline } }
    };

    private readonly Dictionary<MaterialButtonType, double> _borderWidths = new()
    {
        { MaterialButtonType.Outlined, 1 },
        { MaterialButtonType.Custom, 1 }
    };

    #endregion Attributes

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Type">Type</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialButtonType), typeof(MaterialButton), defaultValue: DefaultButtonType, propertyChanged: (bindable, oldValue, newValue) =>
    {
        if (bindable is MaterialButton self)
        {
            if (Enum.IsDefined(typeof(MaterialButtonType), oldValue) &&
                Enum.IsDefined(typeof(MaterialButtonType), newValue) &&
                (MaterialButtonType)oldValue != (MaterialButtonType)newValue)
            {
                self.UpdateLayoutAfterTypeChanged((MaterialButtonType)newValue);
            }
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Command">Command</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MaterialButton));

    /// <summary>
    /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialButton));

    /// <summary>
    /// The backing store for the <see cref="ContentLayout">ContentLayout</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ContentLayoutProperty = BindableProperty.Create(nameof(ContentLayout), typeof(ButtonContentLayout), typeof(MaterialButton), defaultValue: DefaultContentLayout, propertyChanged: (bindable, oldValue, newValue) =>
    {
        if (bindable is MaterialButton self)
        {
            if ((newValue == null && oldValue != null) ||
                (newValue is ButtonContentLayout newLayout && (oldValue == null || (oldValue is ButtonContentLayout oldLayout && !oldLayout.Equals(newLayout)))))
            {
                self.UpdatePadding();
            }
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialButton));

    /// <summary>
    /// The backing store for the <see cref="TextColor">TextColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(MaterialButton), defaultValue: DefaultTextColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetTextColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="IconTintColor">IconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconTintColorProperty = BindableProperty.Create(nameof(IconTintColor), typeof(Color), typeof(MaterialButton), defaultValue: DefaultTintColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetIconTintColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="InternalIconTintColor">InternalIconTintColor</see> bindable property.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    internal static readonly BindableProperty InternalTintColorProperty = BindableProperty.Create(nameof(InternalIconTintColor), typeof(Color), typeof(MaterialButton), defaultValue: DefaultTintColor);

    /// <summary>
    /// The backing store for the <see cref="ApplyIconTintColor">ApplyIconTintColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ApplyIconTintColorProperty = BindableProperty.Create(nameof(ApplyIconTintColor), typeof(bool), typeof(MaterialButton), defaultValue: DefaultApplyIconTintColor);

    /// <summary>
    /// The backing store for the <see cref="IconSize">IconSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(nameof(IconSize), typeof(Size), typeof(MaterialButton), defaultValue: DefaultIconSize);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialButton), Button.CharacterSpacingProperty.DefaultValue);

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialButton), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialButton), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="TextTransform">TextTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextTransformProperty = BindableProperty.Create(nameof(TextTransform), typeof(TextTransform), typeof(MaterialButton), defaultValue: Button.TextTransformProperty.DefaultValue);

    /// <summary>
    /// The backing store for the <see cref="FontAttributes">FontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(MaterialButton), defaultValue: Button.FontAttributesProperty.DefaultValue);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialButton), defaultValue: Button.FontAutoScalingEnabledProperty.DefaultValue);

    /// <summary>
    /// The backing store for the <see cref="Background">Background</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundProperty = BindableProperty.Create(nameof(Background), typeof(Brush), typeof(MaterialButton), defaultValue: DefaultBackground, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetBackground(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialButton), defaultValue: DefaultBackgroundColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetBackgroundColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BorderWidth">BorderWidth</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderWidthProperty = BindableProperty.Create(nameof(BorderWidth), typeof(double), typeof(MaterialButton), defaultValue: DefaultBorderWidth, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetBorderWidth(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BorderColor">BorderColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BorderColorProperty = BindableProperty.Create(nameof(BorderColor), typeof(Color), typeof(MaterialButton), defaultValue: DefaultBorderColor, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetBorderColor(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="CornerRadius">CornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(nameof(CornerRadius), typeof(int), typeof(MaterialButton), defaultValue: DefaultCornerRadius);

    /// <summary>
    /// The backing store for the <see cref="ImageSource">ImageSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ImageSourceProperty = BindableProperty.Create(nameof(ImageSource), typeof(ImageSource), typeof(MaterialButton), propertyChanged: (bindable, oldValue, newValue) =>
    {
        if (bindable is MaterialButton self)
        {
            if ((newValue == null && oldValue != null) ||
                (newValue is ImageSource newImage && (oldValue == null || (oldValue is ImageSource oldImage && !oldImage.Equals(newImage)))))
            {
                self.UpdatePadding();
            }
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Padding">Padding</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty PaddingProperty = BindableProperty.Create(nameof(Padding), typeof(Thickness), typeof(MaterialButton), defaultValue: DefaultPadding, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.UpdatePadding();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="LineBreakMode">LineBreakMode</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LineBreakModeProperty = BindableProperty.Create(nameof(LineBreakMode), typeof(LineBreakMode), typeof(MaterialButton), defaultValue: Button.LineBreakModeProperty.DefaultValue);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialButton), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialButton));

    /// <summary>
    /// The backing store for the <see cref="HeightRequest">HeightRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty HeightRequestProperty = BindableProperty.Create(nameof(HeightRequest), typeof(double), typeof(MaterialButton), defaultValue: DefaultHeightRequest);

    /// <summary>
    /// The backing store for the <see cref="IsBusy">IsBusy</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(nameof(IsBusy), typeof(bool), typeof(MaterialButton), defaultValue: false, propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialButton { _button: not null } self)
        {
            self._button.IsVisible = !(bool)newValue;
            self._activityIndicatorContainer.IsVisible = !self._button.IsVisible;
        }
    });

    /// <summary>
    /// The backing store for the <see cref="BusyIndicatorColor">BusyIndicatorColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BusyIndicatorColorProperty = BindableProperty.Create(nameof(BusyIndicatorColor), typeof(Color), typeof(MaterialButton), defaultValueCreator: DefaultBusyIndicatorColor);

    /// <summary>
    /// The backing store for the <see cref="BusyIndicatorSize">BusyIndicatorSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty BusyIndicatorSizeProperty = BindableProperty.Create(nameof(BusyIndicatorSize), typeof(double), typeof(MaterialButton), defaultValue: DefaultBusyIndicatorSize);

    /// <summary>
    /// The backing store for the <see cref="CustomBusyIndicator">CustomBusyIndicator</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CustomBusyIndicatorProperty = BindableProperty.Create(nameof(CustomBusyIndicator), typeof(View), typeof(MaterialButton), propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialButton self)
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
    public new static readonly BindableProperty ShadowProperty = BindableProperty.Create(nameof(Shadow), typeof(Shadow), typeof(MaterialButton), defaultValue: DefaultShadow, propertyChanged: (bindable, _, _) =>
    {
        if (bindable is MaterialButton self)
        {
            self.SetShadow(self.Type);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="TextDecorations">TextDecorations</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextDecorationsProperty = BindableProperty.Create(nameof(TextDecorations), typeof(TextDecorations), typeof(MaterialButton), defaultValue: TextDecorations.None);

    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialButton), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="Button">Button</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public Button? InternalButton => _button;

    /// <summary>
    /// Gets or sets the button type according to <see cref="MaterialButtonType">MaterialButtonType</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialButtonType.Filled">MaterialButtonType.Filled</see>
    /// </default>
    public MaterialButtonType Type
    {
        get => (MaterialButtonType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the button is tapped.
    /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>; it doesn't change <see cref="VisualElement.IsEnabled">IsEnabled</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// The command runs on the native button click, so it's also triggered from the keyboard and by screen readers. It doesn't run when the touch is cancelled (for example, when a scroll starts on the button or the finger is lifted outside it).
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
    /// Gets or sets an object that controls the position of the button image and the spacing between the button's image and the button's text.
    /// This is a bindable property.
    /// </summary>
    public ButtonContentLayout ContentLayout
    {
        get => (ButtonContentLayout)GetValue(ContentLayoutProperty);
        set => SetValue(ContentLayoutProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding for the button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Thickness">Thickness(24, 0)</see>
    /// </default>
    /// <remarks>While the default value is kept, the padding is adjusted automatically when the button shows an <see cref="ImageSource">ImageSource</see>.</remarks>
    public new Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets how <see cref="Text">Text</see> is shown when it doesn't fit in the button.
    /// This is a bindable property.
    /// </summary>
    public LineBreakMode LineBreakMode
    {
        get => (LineBreakMode)GetValue(LineBreakModeProperty);
        set => SetValue(LineBreakModeProperty, value);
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
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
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
    /// Gets or sets the image (icon) displayed on the button, next to the text.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>Use <see cref="ContentLayout">ContentLayout</see> to set the position of the image.</remarks>
    public ImageSource ImageSource
    {
        get => (ImageSource)GetValue(ImageSourceProperty);
        set => SetValue(ImageSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the text displayed as the content of the button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>Changing the text of a button will trigger a layout cycle.</remarks>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the text of the button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.OnPrimary">MaterialLightTheme.OnPrimary</see> - Dark: <see cref="MaterialDarkTheme.OnPrimary">MaterialDarkTheme.OnPrimary</see>
    /// </default>
    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the icon of the button.
    /// This is a bindable property.
    /// </summary>
    public Color? IconTintColor
    {
        get => (Color?)GetValue(IconTintColorProperty);
        set => SetValue(IconTintColorProperty, value);
    }

    /// <summary>
    /// This property is for internal use by the control. The <see cref="IconTintColor">IconTintColor</see> property should be used instead.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public Color? InternalIconTintColor
    {
        get => (Color?)GetValue(InternalTintColorProperty);
        set => SetValue(InternalTintColorProperty, value);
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
    /// Gets or sets the icon size.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Size.Zero">Size.Zero</see>
    /// </default>
    /// <remarks>With the default value of <see cref="Size.Zero">Size.Zero</see>, the icon size is handled by each platform's native behavior. If a size is specified, that size is applied to the icon on all platforms.</remarks>
    public Size IconSize
    {
        get => (Size)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing between each of the characters of <see cref="Text">Text</see> when displayed on the button.
    /// This is a bindable property.
    /// </summary>
    public double CharacterSpacing
    {
        get => (double)GetValue(CharacterSpacingProperty);
        set => SetValue(CharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that indicates whether the font for the text of this button is bold, italic, or neither.
    /// This is a bindable property.
    /// </summary>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributesProperty);
        set => SetValue(FontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the text of this button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Medium">MaterialFontFamily.Medium</see>
    /// </default>
    public string FontFamily
    {
        get => (string)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the size of the font for the text of this button.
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
    /// Gets or sets whether the font of this button scales automatically according to the operating system settings.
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
    /// Applies text transformation to the <see cref="Text">Text</see> displayed on this button.
    /// This is a bindable property.
    /// </summary>
    public TextTransform TextTransform
    {
        get => (TextTransform)GetValue(TextTransformProperty);
        set => SetValue(TextTransformProperty, value);
    }

    /// <summary>
    /// Gets or sets the animation to be executed when the button is touched.
    /// The animation runs when the button is pressed and reverts when it's released.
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
    /// Gets or sets a custom animation to be executed when the button is touched.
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
    /// Gets or sets <see cref="TextDecorations">decorations</see> for the button text.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextDecorations.None">TextDecorations.None</see>
    /// </default>
    public TextDecorations TextDecorations
    {
        get => (TextDecorations)GetValue(TextDecorationsProperty);
        set => SetValue(TextDecorationsProperty, value);
    }

    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    /// 
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The <see cref="Button">Button</see> control uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The button's busy indicator uses the identifier "{AutomationId}_BusyIndicator".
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
    /// Occurs when the button is clicked: tapped, or activated from the keyboard or by an accessibility action.
    /// It's raised after <see cref="Command">Command</see> runs, and it isn't raised when the touch is cancelled (scroll, finger lifted outside the button).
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
    /// Occurs when the button is pressed.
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
    /// Occurs when the touch on the button ends, including when it's cancelled (scroll, finger lifted outside the button).
    /// Use <see cref="Clicked">Clicked</see> or <see cref="Command">Command</see> to react only to completed taps.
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
    /// Occurs when the button is touched: pressed or released.
    /// As with <see cref="Released">Released</see>, a release is also reported when the touch is cancelled.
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

    /// <summary>
    /// Occurs when the button is focused.
    /// </summary>
    public new event EventHandler<FocusEventArgs> Focused
    {
        add
        {
            lock (_objectLock)
            {
                if (_button != null)
                {
                    _button.Focused += value;
                }
            }
        }
        remove
        {
            lock (_objectLock)
            {
                if (_button != null)
                {
                    _button.Focused -= value;
                }
            }
        }
    }

    /// <summary>
    /// Occurs when the button is unfocused.
    /// </summary>
    public new event EventHandler<FocusEventArgs> Unfocused
    {
        add
        {
            lock (_objectLock)
            {
                if (_button != null)
                {
                    _button.Unfocused += value;
                }
            }
        }
        remove
        {
            lock (_objectLock)
            {
                if (_button != null)
                {
                    _button.Unfocused -= value;
                }
            }
        }
    }

    /// <summary>
    /// Called when the internal button gains or loses focus. Moves the control to the Focused or Normal visual state.
    /// </summary>
    /// <param name="sender">The internal button.</param>
    /// <param name="e">The focus event data.</param>
    protected virtual void InternalFocusHandler(object? sender, FocusEventArgs e)
    {
        VisualStateManager.GoToState(this,
            e.IsFocused ? ButtonCommonStates.Focused : ButtonCommonStates.Normal);
    }

    /// <summary>
    /// Called when the internal button is pressed. Moves the control to the Pressed visual state and raises <see cref="Pressed">Pressed</see> and <see cref="Touch">Touch</see>.
    /// </summary>
    /// <param name="sender">The internal button.</param>
    /// <param name="e">The event data.</param>
    protected virtual void InternalPressedHandler(object? sender, EventArgs e)
    {
        VisualStateManager.GoToState(this, ButtonCommonStates.Pressed);
        OnTouch(TouchEventType.Pressed);
    }

    /// <summary>
    /// Called when the touch on the internal button ends, including when it's cancelled. Moves the control back to the Normal visual state and raises <see cref="Released">Released</see> and <see cref="Touch">Touch</see>.
    /// </summary>
    /// <param name="sender">The internal button.</param>
    /// <param name="e">The event data.</param>
    protected virtual void InternalReleasedHandler(object? sender, EventArgs e)
    {
        VisualStateManager.GoToState(this, ButtonCommonStates.Normal);
        OnTouch(TouchEventType.Released);
    }

    /// <summary>
    /// Called when the internal button is clicked (tap, keyboard or accessibility action). Runs <see cref="Command">Command</see> and raises <see cref="Clicked">Clicked</see>.
    /// It isn't called when the touch is cancelled (a scroll starting on the button, or the finger lifted outside it).
    /// </summary>
    /// <param name="sender">The internal button.</param>
    /// <param name="e">The event data.</param>
    protected virtual void InternalClickedHandler(object? sender, EventArgs e)
    {
        if (!IsEnabled)
        {
            return;
        }

        if (Command != null && Command.CanExecute(CommandParameter))
        {
            Command.Execute(CommandParameter);
        }

        _clicked?.Invoke(this, EventArgs.Empty);
    }

    #endregion Events

    #region Layout

    private Grid _mainLayout = null!;
    private CustomButton? _button = null!;
    private MaterialProgressIndicator _activityIndicator = null!;
    private View _internalActivityIndicator = null!;
    private Grid _activityIndicatorContainer = null!;

    #endregion Layout

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialButton">MaterialButton</see> class.
    /// </summary>
    public MaterialButton()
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

        // Button
        _button = new()
        {
            Background = Background,
            BackgroundColor = BackgroundColor,
            TextColor = TextColor,
            BorderWidth = BorderWidth,
            BorderColor = BorderColor,
            Padding = Padding,
            Shadow = Shadow
        };

        _button.SetBinding(Button.ContentLayoutProperty, new Binding(nameof(ContentLayout), source: this));
        _button.SetBinding(Button.TextProperty, new Binding(nameof(Text), source: this));
        _button.SetBinding(Button.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        _button.SetBinding(Button.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _button.SetBinding(Button.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _button.SetBinding(Button.TextTransformProperty, new Binding(nameof(TextTransform), source: this));
        _button.SetBinding(Button.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _button.SetBinding(Button.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        _button.SetBinding(Button.CornerRadiusProperty, new Binding(nameof(CornerRadius), source: this));
        _button.SetBinding(Button.ImageSourceProperty, new Binding(nameof(ImageSource), source: this));
        _button.SetBinding(Button.LineBreakModeProperty, new Binding(nameof(LineBreakMode), source: this));
        _button.SetBinding(Button.HeightRequestProperty, new Binding(nameof(HeightRequest), source: this));
        _button.SetBinding(Button.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _button.SetBinding(CustomButton.TextDecorationsProperty, new Binding(nameof(TextDecorations), source: this));
        _button.SetBinding(CustomButton.ApplyIconTintColorProperty, new Binding(nameof(ApplyIconTintColor), source: this));
        _button.SetBinding(CustomButton.IconSizeProperty, new Binding(nameof(IconSize), source: this));
        _button.SetBinding(Button.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        _button.Pressed += InternalPressedHandler;
        _button.Released += InternalReleasedHandler;
        _button.Clicked += InternalClickedHandler;
        _button.Focused += InternalFocusHandler;
        _button.Unfocused += InternalFocusHandler;

        var iconTintColor = new IconTintColorBehavior();
        iconTintColor.SetBinding(IconTintColorBehavior.TintColorProperty, new Binding(nameof(InternalIconTintColor), source: this));
        iconTintColor.SetBinding(IconTintColorBehavior.IsEnabledProperty, new Binding(nameof(ApplyIconTintColor), source: this));
        _button.Behaviors.Add(iconTintColor);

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
        _activityIndicatorContainer.IsVisible = !_button.IsVisible;
        _activityIndicatorContainer.SetBinding(Grid.WidthRequestProperty, new Binding(nameof(Width), source: _button));

        // Main Layout
        var rowDefinition = new RowDefinition();
        rowDefinition.SetBinding(RowDefinition.HeightProperty, new Binding(nameof(HeightRequest), source: this));

        _mainLayout = new()
        {
            _button,
            _activityIndicatorContainer
        };
        _mainLayout.AddRowDefinition(rowDefinition);

        Content = _mainLayout;
    }

    private void UpdateLayoutAfterTypeChanged(MaterialButtonType type)
    {
        SetBackground(type);
        SetBackgroundColor(type);
        SetTextColor(type);
        SetIconTintColor(type);
        SetBorderColor(type);
        SetBorderWidth(type);
        SetShadow(type);
    }

    private void SetBackground(MaterialButtonType type)
    {
        if (_button == null)
        {
            return;
        }

        if (_backgroundColors.TryGetValue(type, out object? background) && background != null)
        {
            if (!object.Equals(Background, DefaultBackground))
            {
                // Set by user
                _button.Background = Background;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.Background = DefaultBackground;
        }
    }

    private void SetBackgroundColor(MaterialButtonType type)
    {
        if (_button == null)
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
                    _button.BackgroundColor = backgroundColor;
                }
                else if (background is AppThemeBindingExtension theme)
                {
                    _button.SetAppTheme(CustomButton.BackgroundColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                _button.BackgroundColor = BackgroundColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.BackgroundColor = DefaultBackgroundColor;
        }
    }

    private void SetTextColor(MaterialButtonType type)
    {
        if (_button == null)
        {
            return;
        }

        if (_textColors.TryGetValue(type, out object? text) && text != null)
        {
            if (object.Equals(TextColor, DefaultTextColor))
            {
                // Default Material value according to Type
                if (text is Color textColor)
                {
                    _button.TextColor = textColor;
                }
                else if (text is AppThemeBindingExtension theme)
                {
                    _button.SetAppTheme(CustomButton.TextColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                _button.TextColor = TextColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.TextColor = DefaultTextColor;
        }
    }

    private void SetIconTintColor(MaterialButtonType type)
    {
        if (_textColors.TryGetValue(type, out object? tint) && tint != null)
        {
            if (object.Equals(IconTintColor, DefaultTintColor))
            {
                // Default Material value according to Type
                if (tint is Color tintColor)
                {
                    InternalIconTintColor = tintColor;
                }
                else if (tint is AppThemeBindingExtension theme)
                {
                    this.SetAppTheme(InternalTintColorProperty, theme.Light, theme.Dark);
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
            InternalIconTintColor = DefaultTintColor;
        }
    }

    private void SetBorderColor(MaterialButtonType type)
    {
        if (_button == null)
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
                    _button.BorderColor = borderColor;
                }
                else if (border is AppThemeBindingExtension theme)
                {
                    _button.SetAppTheme(CustomButton.BorderColorProperty, theme.Light, theme.Dark);
                }
            }
            else
            {
                // Set by user
                _button.BorderColor = BorderColor;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.BorderColor = DefaultBorderColor;
        }
    }

    private void SetBorderWidth(MaterialButtonType type)
    {
        if (_button == null)
        {
            return;
        }

        if (_borderWidths.TryGetValue(type, out double width))
        {
            if (BorderWidth.Equals(DefaultBorderWidth))
            {
                // Default Material value according to Type
                _button.BorderWidth = width;
            }
            else
            {
                // Set by user
                _button.BorderWidth = BorderWidth;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.BorderWidth = DefaultBorderWidth;
        }
    }

    private void SetShadow(MaterialButtonType type)
    {
        if (_button == null)
        {
            return;
        }

        if (_shadows.TryGetValue(type, out Shadow? shadow))
        {
            if (object.Equals(Shadow, DefaultShadow))
            {
                // Default Material value according to Type
                _button.Shadow = shadow;
            }
            else
            {
                // Set by user
                _button.Shadow = Shadow;
            }
        }
        else
        {
            // Unsupported for current button type, ignore
            _button.Shadow = DefaultShadow;
        }
    }

    private void UpdatePadding()
    {
        if (_button == null)
        {
            return;
        }

        var hasIcon = ImageSource != null && ContentLayout != null;

        if (Padding.Equals(DefaultPadding) ||
            ((Padding.Equals(DefaultLeftIconPadding) || Padding.Equals(DefaultRightIconPadding)) && hasIcon))
        {
            // Default Material value according to Type
            if (hasIcon && ContentLayout != null)
            {
                if (ContentLayout.Position == ButtonContentLayout.ImagePosition.Left)
                {
                    _button.Padding = DefaultLeftIconPadding;
                }
                else if (ContentLayout.Position == ButtonContentLayout.ImagePosition.Right
                    && (Padding == DefaultPadding || Padding == DefaultLeftIconPadding))
                {
                    _button.Padding = DefaultRightIconPadding;
                }
            }
        }
        else
        {
            // Set by user
            _button.Padding = Padding;
        }
    }

    #region ITouchable

    /// <inheritdoc />
    public void OnTouch(TouchEventType gestureType)
    {
        Utils.Logger.Debug($"Gesture: {gestureType}");

        if (!IsEnabled || (Command == null && _pressed == null && _released == null && _clicked == null && _touch == null))
        {
            // A button disabled while pressed must still come back from the press animation. A release without
            // a press (or a press on a button with nothing to do) doesn't animate.
            if (gestureType != TouchEventType.Pressed)
            {
                TouchAnimationManager.Animate(this, gestureType);
            }
            return;
        }

        TouchAnimationManager.Animate(this, gestureType);

        _touch?.Invoke(this, new TouchEventArgs(gestureType));

        if (gestureType == TouchEventType.Released)
        {
            // Command and Clicked run from the native button's Clicked event (InternalClickedHandler).
            _released?.Invoke(this, EventArgs.Empty);
        }
        else if (gestureType == TouchEventType.Pressed)
        {
            _pressed?.Invoke(this, EventArgs.Empty);
        }
    }

    #endregion ITouchable

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialButtonStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}

/// <summary>
/// Visual state names used by the button-like controls, in addition to the <see cref="VisualStateManager.CommonStates">common states</see>.
/// </summary>
public abstract class ButtonCommonStates : VisualStateManager.CommonStates
{
    /// <summary>
    /// Visual state applied while the control is pressed.
    /// </summary>
    public const string Pressed = "Pressed";
}