using System.Runtime.CompilerServices;
using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Utils;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines <see cref="MaterialFloatingButton">MaterialFloatingButton</see> types.
/// </summary>
public enum MaterialFloatingButtonType
{
    /// <summary>Default FAB, used to represent the screen’s primary action.</summary>
    FAB,
    /// <summary>Small FAB, used for a secondary, supporting action, or in place of a default FAB in compact window sizes.</summary>
    Small,
    /// <summary>Large FAB, useful when the layout calls for a clear and prominent primary action, and where a larger footprint would help the user engage.</summary>
    Large
}

/// <summary>
/// Defines the screen corner where a <see cref="MaterialFloatingButton">MaterialFloatingButton</see> is placed.
/// </summary>
public enum MaterialFloatingButtonPosition
{
    /// <summary>Top left corner.</summary>
    TopLeft,
    /// <summary>Top right corner.</summary>
    TopRight,
    /// <summary>Bottom left corner.</summary>
    BottomLeft,
    /// <summary>Bottom right corner.</summary>
    BottomRight
}

/// <summary>
/// Floating action buttons (FABs) help people take primary actions and follow Material Design Guidelines. <see href="https://m3.material.io/components/floating-action-button/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialFloatingButton.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialFloatingButton
///       Icon="IconButton"
///       Command="{Binding FloatingButtonActionCommand}"
///       x:Name="MaterialFloatingButton"/&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var floatingButton = new MaterialFloatingButton()
/// {
///     Icon = "IconButton",
///     Command = ActionCommand
/// };
///</code>
///
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/FloatingButtonPage.xaml)
///
/// </example>
/// <todoList>
/// * [Android] Only one floating button can be visible per page.
/// </todoList>
public class MaterialFloatingButton : ContentView, ITouchableView
{
    #region Attributes

    private const MaterialFloatingButtonType DefaultFloatingButtonType = MaterialFloatingButtonType.FAB;
    private const MaterialFloatingButtonPosition DefaultFloatingButtonPosition = MaterialFloatingButtonPosition.BottomRight;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBackgroundColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.PrimaryContainer, Dark = MaterialDarkTheme.PrimaryContainer }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultIconColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnPrimaryContainer, Dark = MaterialDarkTheme.OnPrimaryContainer }.GetValueForCurrentTheme<Color>();
    private static readonly ImageSource DefaultIcon = string.Empty;
    private const double DefaultIconSize = 24;
    private const double DefaultCornerRadius = 16;
    private static readonly Thickness DefaultMargin = new(16);
    private static readonly Thickness DefaultPadding = new(16);
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;

    private FloatingButtonImplementation? _floatingButtonImplementation;
    private Page? _parentPage;
    private bool _updateLayout = true;

    private static readonly IDictionary<MaterialFloatingButtonType, double> IconSizeMappings = new Dictionary<MaterialFloatingButtonType, double> 
    {
        { MaterialFloatingButtonType.FAB, 24 },
        { MaterialFloatingButtonType.Small, 24 },
        { MaterialFloatingButtonType.Large, 36 },
    };
        
    private static readonly IDictionary<MaterialFloatingButtonType, double> CornerRadiusMappings = new Dictionary<MaterialFloatingButtonType, double> 
    {
        { MaterialFloatingButtonType.FAB, 16 },
        { MaterialFloatingButtonType.Small, 12 },
        { MaterialFloatingButtonType.Large, 28 },
    };
        
    private static readonly IDictionary<MaterialFloatingButtonType, double> PaddingMappings = new Dictionary<MaterialFloatingButtonType, double> 
    {
        { MaterialFloatingButtonType.FAB, 16 },
        { MaterialFloatingButtonType.Small, 8 }, 
        { MaterialFloatingButtonType.Large, 30 },
    };
    
    #endregion

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Type">Type</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialFloatingButtonType), typeof(MaterialFloatingButton), defaultValue: DefaultFloatingButtonType);
    
    /// <summary>
    /// The backing store for the <see cref="Position">Position</see> bindable property.
    /// </summary>
    public static readonly BindableProperty PositionProperty = BindableProperty.Create(nameof(Position), typeof(MaterialFloatingButtonPosition), typeof(MaterialFloatingButton), defaultValue: DefaultFloatingButtonPosition);
    
    /// <summary>
    /// The backing store for the <see cref="BackgroundColor">BackgroundColor</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty BackgroundColorProperty = BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(MaterialFloatingButton), defaultValueCreator: DefaultBackgroundColor);
    
    /// <summary>
    /// The backing store for the <see cref="IconColor">IconColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconColorProperty = BindableProperty.Create(nameof(IconColor), typeof(Color), typeof(MaterialFloatingButton), defaultValueCreator: DefaultIconColor);
    
    /// <summary>
    /// The backing store for the <see cref="Icon">Icon</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconProperty = BindableProperty.Create(nameof(Icon), typeof(ImageSource), typeof(MaterialFloatingButton), defaultValue: DefaultIcon);
    
    /// <summary>
    /// The backing store for the <see cref="IconSize">IconSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(nameof(IconSize), typeof(double), typeof(MaterialFloatingButton), defaultValue: DefaultIconSize);
    
    /// <summary>
    /// The backing store for the <see cref="CornerRadius">CornerRadius</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CornerRadiusProperty = BindableProperty.Create(nameof(CornerRadius), typeof(double), typeof(MaterialFloatingButton), defaultValue: DefaultCornerRadius);

    /// <summary>
    /// The backing store for the <see cref="Command">Command</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MaterialFloatingButton));
    
    /// <summary>
    /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialFloatingButton));
    
    /// <summary>
    /// The backing store for the <see cref="HeightRequest">HeightRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty HeightRequestProperty = BindableProperty.Create(nameof(HeightRequest), typeof(double), typeof(MaterialFloatingButton), defaultValue: -1d);

    /// <summary>
    /// The backing store for the <see cref="WidthRequest">WidthRequest</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty WidthRequestProperty = BindableProperty.Create(nameof(WidthRequest), typeof(double), typeof(MaterialFloatingButton), defaultValue: -1d);
    
    /// <summary>
    /// The backing store for the <see cref="Margin">Margin</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty MarginProperty = BindableProperty.Create(nameof(Margin), typeof(Thickness), typeof(MaterialFloatingButton), defaultValue: DefaultMargin);
    
    /// <summary>
    /// The backing store for the <see cref="Padding">Padding</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty PaddingProperty = BindableProperty.Create(nameof(Padding), typeof(Thickness), typeof(MaterialFloatingButton), defaultValue: DefaultPadding);

    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialFloatingButton), null);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialFloatingButton), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialFloatingButton));
    
    #endregion

    #region Properties
    
    private bool Initialized => _parentPage != null;
    
    /// <summary>
    /// Gets or sets the floating button <see cref="MaterialFloatingButtonType">type</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFloatingButtonType.FAB">MaterialFloatingButtonType.FAB</see>
    /// </default>
    /// <remarks>
    /// Changing the type sets <see cref="IconSize">IconSize</see>, <see cref="CornerRadius">CornerRadius</see> and <see cref="Padding">Padding</see> to the values of that type:
    /// FAB: 24, 16 and 16; Small: 24, 12 and 8; Large: 36, 28 and 30.
    /// </remarks>
    public MaterialFloatingButtonType Type
    {
        get => (MaterialFloatingButtonType)GetValue(TypeProperty);
        set => SetValue(TypeProperty, value);
    }

    /// <summary>
    /// Gets or sets the screen corner where the floating button is placed.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFloatingButtonPosition.BottomRight">MaterialFloatingButtonPosition.BottomRight</see>
    /// </default>
    public MaterialFloatingButtonPosition Position
    {
        get => (MaterialFloatingButtonPosition)GetValue(PositionProperty);
        set => SetValue(PositionProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the background <see cref="Color">color</see> of the floating button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.PrimaryContainer">MaterialLightTheme.PrimaryContainer</see> - Dark: <see cref="MaterialDarkTheme.PrimaryContainer">MaterialDarkTheme.PrimaryContainer</see>
    /// </default>
    public new Color BackgroundColor
    {
        get => (Color)GetValue(BackgroundColorProperty);
        set => SetValue(BackgroundColorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> of the floating button icon.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.OnPrimaryContainer">MaterialLightTheme.OnPrimaryContainer</see> - Dark: <see cref="MaterialDarkTheme.OnPrimaryContainer">MaterialDarkTheme.OnPrimaryContainer</see>
    /// </default>
    public Color IconColor
    {
        get => (Color)GetValue(IconColorProperty);
        set => SetValue(IconColorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets the icon of the floating button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// An empty <see cref="ImageSource">ImageSource</see> (no icon)
    /// </default>
    public ImageSource Icon
    {
        get => (ImageSource)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    /// <summary>
    /// Gets or sets the size of the floating button icon.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 24
    /// </default>
    /// <remarks>Changing <see cref="Type">Type</see> sets this property to the size of that type.</remarks>
    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the corner radius of the floating button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 16
    /// </default>
    /// <remarks>Changing <see cref="Type">Type</see> sets this property to the corner radius of that type.</remarks>
    public double CornerRadius
    {
        get => (double)GetValue(CornerRadiusProperty);
        set => SetValue(CornerRadiusProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the floating button is tapped.
    /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>; it doesn't change <see cref="VisualElement.IsEnabled">IsEnabled</see>.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// The command runs on the native tap, so it's also triggered by accessibility actions (TalkBack, VoiceOver).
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
    /// Gets or sets the desired height override of this element.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// -1
    /// </default>
    /// <remarks>
    /// <para>The default value of -1 means the value is unset; the effective minimum height will be zero.</para>
    /// <para><see cref="HeightRequest">HeightRequest</see> does not immediately change the Bounds of an element; setting the <see cref="HeightRequest">HeightRequest</see> will change the resulting height of the element during the next layout pass.</para>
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
    /// -1
    /// </default>
    /// <remarks>
    /// <para>The default value of -1 means the value is unset; the effective minimum width will be zero.</para>
    /// <para><see cref="WidthRequest">WidthRequest</see> does not immediately change the Bounds of an element; setting the <see cref="WidthRequest">WidthRequest</see> will change the resulting width of the element during the next layout pass.</para>
    /// </remarks>
    public new double WidthRequest
    {
        get => (double)GetValue(WidthRequestProperty);
        set => SetValue(WidthRequestProperty, value);
    }

    /// <summary>
    /// Gets or sets the margin between the floating button and the edges of the screen.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Thickness">Thickness(16)</see>
    /// </default>
    public new Thickness Margin
    {
        get => (Thickness)GetValue(MarginProperty);
        set => SetValue(MarginProperty, value);
    }

    /// <summary>
    /// Gets or sets the padding between the floating button border and its icon.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Thickness">Thickness(16)</see>
    /// </default>
    /// <remarks>Changing <see cref="Type">Type</see> sets this property to the padding of that type.</remarks>
    public new Thickness Padding
    {
        get => (Thickness)GetValue(PaddingProperty);
        set => SetValue(PaddingProperty, value);
    }

    /// <summary>
    /// Gets or sets the animation to be executed when the floating button is touched.
    /// The animation runs when the floating button is pressed and reverts when it's released.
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
    /// Gets or sets a custom animation to be executed when the floating button is touched.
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
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    ///
    /// Note: On Android, the value assigned to this AutomationId property
    /// will be mapped to the native Android property ContentDescription (content-desc),
    /// unlike most other controls where it maps to the Id (resource-id) property.
    /// </remarks>
    public new string AutomationId
    {
        get => (string)GetValue(AutomationIdProperty);
        set => SetValue(AutomationIdProperty, value);
    }

    #endregion

    /// <summary>
    /// Unsubscribes from the Appearing and Disappearing events of the parent page.
    /// </summary>
    ~MaterialFloatingButton()
    {
        if (_parentPage is null) return;
        
        _parentPage.Appearing -= Appearing;
        _parentPage.Disappearing -= Disappearing;
    }

    #region Events

    /// <summary>
    /// Occurs when the floating button is touched: pressed, released, cancelled or ignored.
    /// </summary>
    public event EventHandler<TouchEventArgs>? Touch;

    #endregion

    #region ITouchableView

    /// <summary>
    /// Runs the touch animation and raises <see cref="Touch">Touch</see>.
    /// <see cref="Command">Command</see> doesn't run from here: it runs on the native tap, which accessibility services (TalkBack, VoiceOver) also trigger.
    /// </summary>
    /// <param name="gestureType">The type of touch event.</param>
    public void OnTouch(TouchEventType gestureType)
    {
        Logger.Debug($"Gesture: {gestureType}");

        // Animate before the IsEnabled check: a control disabled while pressed must still come back from the
        // press animation. The manager skips the press animation when disabled, and a release without a press
        // does nothing.
        TouchAnimationManager.Animate(this, gestureType);
        if (!IsEnabled) return;

        Touch?.Invoke(this, new TouchEventArgs(gestureType));
    }

    internal void OnClicked()
    {
        if (IsEnabled && (Command?.CanExecute(CommandParameter) ?? false))
        {
            Command.Execute(CommandParameter);
        }
    }

    #endregion

    #region Methods

    /// <inheritdoc />
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        // Always notify first: bindings, triggers and the handler rely on PropertyChanged.
        base.OnPropertyChanged(propertyName);

        switch (propertyName)
        {
            case nameof(Opacity):
            case nameof(Scale):
                // Touch animations run on this element (FadeTo/ScaleTo), but what is on screen is the native
                // floating view: mirror them there instead of rebuilding it on every frame.
                _floatingButtonImplementation?.ApplyTouchFeedback(Opacity, Scale);
                break;

            case nameof(IsVisible):
                Logger.Debug($"Change visibility to '{IsVisible}'");
                if (IsVisible) Show();
                else Hide();
                break;
            
            case nameof(Type):
                Logger.Debug($"Set type '{Type}'");
                if (!IconSizeMappings.TryGetValue(Type, out var iconSize)
                    || !CornerRadiusMappings.TryGetValue(Type, out var cornerRadius)
                    || !PaddingMappings.TryGetValue(Type, out var padding))
                    throw new ArgumentOutOfRangeException();

                WithoutUpdatingLayout(() =>
                {
                    IconSize = iconSize;
                    CornerRadius = cornerRadius;
                    Padding = padding;
                    _updateLayout = true;
                });
                UpdateLayout();
                
                break;
            
            case nameof(BackgroundColor):
            case nameof(Margin):
            case nameof(CornerRadius):
            case nameof(Padding):
            case nameof(Icon):
            case nameof(IconSize):    
            case nameof(IconColor):
            case nameof(Position):
            case nameof(HeightRequest):
            case nameof(WidthRequest):
            case nameof(Command):
            case nameof(CommandParameter):
            case nameof(IsEnabled):
                UpdateLayout();
                break;
            
            case nameof(Window):
                if (Window is null || _parentPage is not null) return;
            
                _parentPage = this.GetParent<Page>();
                if (_parentPage is null) return;
            
                Logger.Debug($"Initialize component on '{_parentPage.GetType().FullName}' page");
                _parentPage.Appearing += Appearing;
                _parentPage.Disappearing += Disappearing;
                
                UpdateLayout();
                break;
        }
    }

    private void WithoutUpdatingLayout(Action action)
    {
        _updateLayout = false;
        action();
        _updateLayout = true;
    }

    private void UpdateLayout()
    {
        if (!Initialized || !_updateLayout) return;
        
        Logger.Debug("Updating layout");
        try
        {
#if IOS || MACCATALYST
            if (_floatingButtonImplementation != null)
            {
                _floatingButtonImplementation.Dispose();
            }
#endif
            _floatingButtonImplementation = new(this);
            Show();
            Logger.Debug("Layout updated");
        }
        catch (Exception ex)
        {
            Logger.LogException("ERROR updating layout", ex);
        }
    }

    private void Show()
    {
        if (!IsVisible) return;
        _floatingButtonImplementation?.Show();
    }

    private void Hide()
    {
        _floatingButtonImplementation?.Dismiss();
    }

    private void Appearing(object? sender, EventArgs e) => Show();
    
    private void Disappearing(object? sender, EventArgs e) => Hide();
    
    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialFloatingButtonStyles();
        return resourceDictionary.Values.OfType<Style>();
    }
    
    #endregion
}
