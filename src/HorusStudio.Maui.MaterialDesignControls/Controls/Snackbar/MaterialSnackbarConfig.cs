namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines the position of a <see cref="IMaterialSnackbar">Snackbar</see> on the screen.
/// </summary>
public enum MaterialSnackbarPosition
{
    /// <summary>
    /// Displayed at the bottom of the screen.
    /// </summary>
    Bottom,
    /// <summary>
    /// Displayed at the top of the screen.
    /// </summary>
    Top
}

/// <summary>
/// User-defined configuration to display a <see cref="IMaterialSnackbar">Snackbar</see>.
/// </summary>
/// <param name="message">Message to be displayed on the snackbar.</param>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSnackbar.gif</img>
///
/// <h3>C# sample</h3>
/// <code>
/// IMaterialSnackbar _snackbar = ...
/// var config = new MaterialSnackbarConfig("Lorem ipsum dolor sit amet")
/// {
///     LeadingIcon = new MaterialSnackbarConfig.IconConfig("info.png", () => Console.WriteLine("Leading icon tapped!")),
///     TrailingIcon = new MaterialSnackbarConfig.IconConfig("ic_close.png", () => Console.WriteLine("Trailing icon tapped!"))
/// };
/// _snackbar.Show(config);
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SnackbarPage.xaml)
/// 
/// </example>
/// <todoList>
/// * Add FontFamily configuration
/// </todoList>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public class MaterialSnackbarConfig(string message)
{
    #region Default values
    
    private static readonly Func<Color> DefaultBackgroundColorBuilder = () => new AppThemeBindingExtension { Light = MaterialLightTheme.InverseSurface, Dark = MaterialDarkTheme.InverseSurface }.GetValueForCurrentTheme<Color>();
    private static readonly Func<Color> DefaultTextColorBuilder = () => new AppThemeBindingExtension { Light = MaterialLightTheme.InverseOnSurface, Dark = MaterialDarkTheme.InverseOnSurface }.GetValueForCurrentTheme<Color>();
    private static readonly Func<double> DefaultFontSizeBuilder = () => MaterialFontSize.BodyMedium;
    private static readonly Func<double> DefaultCharacterSpacingBuilder = () => 0;
    private static readonly Func<LineBreakMode> DefaultLineBreakModeBuilder = () => LineBreakMode.WordWrap;
    private static readonly Func<FontAttributes> DefaultFontAttributesBuilder = () => FontAttributes.None;
    private static readonly Func<Color> DefaultActionColorBuilder = () => new AppThemeBindingExtension { Light = MaterialLightTheme.InversePrimary, Dark = MaterialDarkTheme.InversePrimary }.GetValueForCurrentTheme<Color>();
    private static readonly Func<double> DefaultActionSizeBuilder = () => MaterialFontSize.BodyMedium;
    private static readonly Func<Color> DefaultIconColorBuilder = () => new AppThemeBindingExtension { Light = MaterialLightTheme.InverseOnSurface, Dark = MaterialDarkTheme.InverseOnSurface }.GetValueForCurrentTheme<Color>();

    private static Color? _defaultBackgroundColor;
    private static Color? _defaultTextColor;
    private static double? _defaultFontSize;
    private static LineBreakMode? _defaultLineBreakMode;
    private static FontAttributes? _defaultFontAttributes;
    private static double? _defaultCharacterSpacing;
    private static Color? _defaultActionColor;
    private static double? _defaultActionSize;
    private static Color? _defaultIconColor;
    
    /// <summary>
    /// Margin to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>24</default>
    public static Thickness DefaultMargin { get; set; } = new(24);
    
    /// <summary>
    /// Padding to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>16</default>
    public static Thickness DefaultPadding { get; set; } = new(16);
    
    /// <summary>
    /// Position to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default><see cref="MaterialSnackbarPosition.Bottom">MaterialSnackbarPosition.Bottom</see></default>
    public static MaterialSnackbarPosition DefaultPosition { get; set; } = MaterialSnackbarPosition.Bottom;
    
    /// <summary>
    /// Icon size to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>24</default>
    public static int DefaultIconSize { get; set; } = 24;
    
    /// <summary>
    /// Corner radius to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>8</default>
    public static float DefaultCornerRadius { get; set; } = 8f;

    /// <summary>
    /// Background <see cref="Color">color</see> to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseSurface">MaterialLightTheme.InverseSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseSurface">MaterialDarkTheme.InverseSurface</see>
    /// </default>
    public static Color DefaultBackgroundColor
    {
        get => _defaultBackgroundColor ?? DefaultBackgroundColorBuilder();
        set => _defaultBackgroundColor = value;
    }
    
    /// <summary>
    /// Text <see cref="Color">color</see> to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseOnSurface">MaterialLightTheme.InverseOnSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseOnSurface">MaterialDarkTheme.InverseOnSurface</see>
    /// </default>
    public static Color DefaultTextColor
    {
        get => _defaultTextColor ?? DefaultTextColorBuilder();
        set => _defaultTextColor = value;
    }
    
    /// <summary>
    /// Text font size to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see>
    /// </default>
    public static double DefaultFontSize 
    {
        get => _defaultFontSize ?? DefaultFontSizeBuilder();
        set => _defaultFontSize = value;
    }
    
    /// <summary>
    /// Text character spacing to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    public static double DefaultCharacterSpacing
    {
        get => _defaultCharacterSpacing ?? DefaultCharacterSpacingBuilder();
        set => _defaultCharacterSpacing = value;
    }
    
    /// <summary>
    /// Line break mode to be applied by default to the <see cref="Message">Message</see> of every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// <see cref="LineBreakMode.WordWrap">LineBreakMode.WordWrap</see>
    /// </default>
    public static LineBreakMode DefaultLineBreakMode
    {
        get => _defaultLineBreakMode ?? DefaultLineBreakModeBuilder();
        set => _defaultLineBreakMode = value;
    }

    /// <summary>
    /// Font attributes (bold, italic or neither) to be applied by default to the text of every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set them.
    /// </summary>
    /// <default>
    /// <see cref="FontAttributes.None">FontAttributes.None</see>
    /// </default>
    public static FontAttributes DefaultFontAttributes
    {
        get => _defaultFontAttributes ?? DefaultFontAttributesBuilder();
        set => _defaultFontAttributes = value;
    }
    
    /// <summary>
    /// Action text <see cref="Color">color</see> to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InversePrimary">MaterialLightTheme.InversePrimary</see> - Dark: <see cref="MaterialDarkTheme.InversePrimary">MaterialDarkTheme.InversePrimary</see>
    /// </default>
    public static Color DefaultActionColor 
    {
        get => _defaultActionColor ?? DefaultActionColorBuilder();
        set => _defaultActionColor = value;
    }
    
    /// <summary>
    /// Action font size to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see>
    /// </default>
    public static double DefaultActionSize 
    {
        get => _defaultActionSize ?? DefaultActionSizeBuilder();
        set => _defaultActionSize = value;
    }
    
    /// <summary>
    /// Action text <see cref="TextDecorations">decorations</see> to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// <see cref="TextDecorations.None">TextDecorations.None</see>
    /// </default>
    public static TextDecorations DefaultActionTextDecorations { get; set; }
    
    /// <summary>
    /// Icon <see cref="Color">color</see> to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseOnSurface">MaterialLightTheme.InverseOnSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseOnSurface">MaterialDarkTheme.InverseOnSurface</see>
    /// </default>
    public static Color DefaultIconColor 
    {
        get => _defaultIconColor ?? DefaultIconColorBuilder();
        set => _defaultIconColor = value;
    }
    
    /// <summary>
    /// Duration to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>3 seconds</default>
    /// <remarks>A value less than or equal to zero keeps the snackbar visible until it is dismissed.</remarks>
    public static TimeSpan DefaultDuration { get; set; } = TimeSpan.FromSeconds(3);
    
    /// <summary>
    /// Spacing between components to be applied by default to every <see cref="IMaterialSnackbar">Snackbar</see> that doesn't set one.
    /// </summary>
    /// <default>16</default>
    public static int DefaultSpacing { get; set; } = 16;
    
    #endregion Default values
    
    #region Attributes
    
    private Color? _backgroundColor;
    private float? _cornerRadius;
    private double? _fontSize;
    private double? _characterSpacing;
    private LineBreakMode? _lineBreakMode;
    private FontAttributes? _fontAttributes;
    private Color? _textColor;
    private Thickness? _margin;
    private Thickness? _padding;
    private MaterialSnackbarPosition? _position;
    private TimeSpan? _duration;
    private int? _spacing;
    private string? _automationId;
    
    #endregion Attributes
    
    #region Properties
    
    /// <summary>
    /// Gets the text to be displayed on the snackbar.
    /// </summary>
    public string Message { get; } = message;
    
    /// <summary>
    /// Gets or sets the background color of the snackbar.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseSurface">MaterialLightTheme.InverseSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseSurface">MaterialDarkTheme.InverseSurface</see>
    /// </default>
    public Color BackgroundColor
    {
        get => _backgroundColor ?? DefaultBackgroundColor;
        set => _backgroundColor = value;
    }

    /// <summary>
    /// Gets or sets the corner radius of the snackbar.
    /// </summary>
    /// <default>8</default>
    public float CornerRadius
    {
        get => _cornerRadius ?? DefaultCornerRadius; 
        set => _cornerRadius = value;
    }
    
    /// <summary>
    /// Gets or sets the text font size of the snackbar.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see>
    /// </default>
    public double FontSize
    {
        get => _fontSize ?? DefaultFontSize; 
        set => _fontSize = value;
    }
    
    /// <summary>
    /// Gets or sets the text character spacing of the snackbar.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    public double CharacterSpacing
    {
        get => _characterSpacing ?? DefaultCharacterSpacing; 
        set => _characterSpacing = value;
    }
    
    /// <summary>
    /// Gets or sets how the <see cref="Message">Message</see> is shown when its length overflows the size of the snackbar.
    /// </summary>
    /// <default>
    /// <see cref="LineBreakMode.WordWrap">LineBreakMode.WordWrap</see>
    /// </default>
    public LineBreakMode LineBreakMode
    {
        get => _lineBreakMode ?? DefaultLineBreakMode; 
        set => _lineBreakMode = value;
    }
    
    /// <summary>
    /// Gets or sets a value that indicates whether the font for the text of the snackbar is bold, italic, or neither.
    /// </summary>
    /// <default>
    /// <see cref="FontAttributes.None">FontAttributes.None</see>
    /// </default>
    public FontAttributes FontAttributes
    {
        get => _fontAttributes ?? DefaultFontAttributes; 
        set => _fontAttributes = value;
    }
    
    /// <summary>
    /// Gets or sets the text color of the snackbar.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.InverseOnSurface">MaterialLightTheme.InverseOnSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseOnSurface">MaterialDarkTheme.InverseOnSurface</see>
    /// </default>
    public Color TextColor 
    {
        get => _textColor ?? DefaultTextColor;
        set => _textColor = value;
    }

    /// <summary>
    /// Gets or sets the margin of the snackbar.
    /// </summary>
    /// <default>24</default>
    public Thickness Margin 
    { 
        get => _margin ?? DefaultMargin;
        set => _margin = value;
    }
    
    /// <summary>
    /// Gets or sets the padding of the snackbar.
    /// </summary>
    /// <default>16</default>
    public Thickness Padding 
    { 
        get => _padding ?? DefaultPadding;
        set => _padding = value;
    }

    /// <summary>
    /// Gets or sets the position of the snackbar on the screen.
    /// </summary>
    /// <default>
    /// <see cref="MaterialSnackbarPosition.Bottom">MaterialSnackbarPosition.Bottom</see>
    /// </default>
    public MaterialSnackbarPosition Position
    {
        get => _position ?? DefaultPosition; 
        set => _position = value;
    }

    /// <summary>
    /// Gets or sets how long the snackbar is displayed.
    /// </summary>
    /// <default>3 seconds</default>
    /// <remarks>A value less than or equal to zero keeps the snackbar visible until it is dismissed.</remarks>
    public TimeSpan Duration
    {
        get => _duration ?? DefaultDuration; 
        set => _duration = value;
    }
    
    /// <summary>
    /// Gets or sets the configuration of the leading icon, if any.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public IconConfig? LeadingIcon { get; set; }
    
    /// <summary>
    /// Gets or sets the configuration of the trailing icon, if any.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public IconConfig? TrailingIcon { get; set; }
    
    /// <summary>
    /// Gets or sets the configuration of the action button, if any.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public ActionConfig? Action { get; set; }
    
    /// <summary>
    /// Gets or sets an action to be executed when the snackbar is dismissed.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>It is invoked whether the snackbar was shown with <see cref="IMaterialSnackbar.Show(MaterialSnackbarConfig)">Show</see> or <see cref="IMaterialSnackbar.ShowAsync(MaterialSnackbarConfig, CancellationToken)">ShowAsync</see>, and whether it is dismissed by its duration, its action button or a cancellation.</remarks>
    public Action? OnDismissed { get; set; }
    
    /// <summary>
    /// Gets or sets the space between the snackbar components.
    /// </summary>
    /// <default>16</default>
    public int Spacing
    {
        get => _spacing ?? DefaultSpacing; 
        set => _spacing = value;
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with the snackbar.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// When set, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The snackbar's message label uses the identifier "{AutomationId}_Message".
    /// - The snackbar's leading icon uses the identifier "{AutomationId}_LeadingIcon".
    /// - The snackbar's trailing icon uses the identifier "{AutomationId}_TrailingIcon".
    /// - The snackbar's action button uses the identifier "{AutomationId}_Action".
    /// 
    /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
    ///
    /// Note: On Android, the value assigned to this AutomationId property
    /// will be mapped to the native Android property ContentDescription (content-desc),
    /// unlike most other controls where it maps to the Id (resource-id) property.
    /// </remarks>
    public string? AutomationId
    {
        get => _automationId; 
        set => _automationId = value;
    }

    #endregion Properties
    
    internal static void Configure(MaterialSnackbarOptions options)
    {
        if (options.DefaultDuration != null) DefaultDuration = options.DefaultDuration.Value;
        if (options.DefaultActionColor != null) DefaultActionColor = options.DefaultActionColor;
        if (options.DefaultBackgroundColor != null) DefaultBackgroundColor = options.DefaultBackgroundColor;
        if (options.DefaultIconColor != null) DefaultIconColor = options.DefaultIconColor;
        if (options.DefaultTextColor != null) DefaultTextColor = options.DefaultTextColor;
        if (options.DefaultPadding != null) DefaultPadding = options.DefaultPadding.Value;
        if (options.DefaultMargin != null) DefaultMargin = options.DefaultMargin.Value;
        if (options.DefaultPosition != null) DefaultPosition = options.DefaultPosition.Value;
        if (options.DefaultSpacing != null) DefaultSpacing = options.DefaultSpacing.Value;
        if (options.DefaultActionSize != null) DefaultActionSize = options.DefaultActionSize.Value;
        if (options.DefaultActionTextDecorations != null) DefaultActionTextDecorations = options.DefaultActionTextDecorations.Value;
        if (options.DefaultCornerRadius != null) DefaultCornerRadius = options.DefaultCornerRadius.Value;
        if (options.DefaultFontSize != null) DefaultFontSize = options.DefaultFontSize.Value;
        if (options.DefaultCharacterSpacing != null) DefaultCharacterSpacing = options.DefaultCharacterSpacing.Value;
        if (options.DefaultLineBreakMode != null) DefaultLineBreakMode = options.DefaultLineBreakMode.Value;
        if (options.DefaultFontAttributes != null) DefaultFontAttributes = options.DefaultFontAttributes.Value;
        if (options.DefaultIconSize != null) DefaultIconSize = options.DefaultIconSize.Value;
    }
    
    /// <summary>
    /// User-defined configuration for an icon button on a <see cref="IMaterialSnackbar">Snackbar</see>.
    /// </summary>
    /// <param name="source">Icon <see cref="ImageSource">source</see>.</param>
    /// <param name="action">Action to be executed when the icon is tapped.</param>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public class IconConfig(ImageSource source, Action? action = null) : BaseActionConfig(action)
    {
        /// <summary>
        /// Gets the icon source.
        /// </summary>
        /// <remarks>Required.</remarks>
        public ImageSource Source { get; } = source;

        private int? _size;
        /// <summary>
        /// Gets or sets the icon size.
        /// </summary>
        /// <default>24</default>
        public int Size
        {
             get => _size ?? DefaultIconSize;
             set => _size = value;
        }
    }

    /// <summary>
    /// User-defined configuration for an action button on a <see cref="IMaterialSnackbar">Snackbar</see>.
    /// </summary>
    /// <param name="text">Text of the action button.</param>
    /// <param name="action">Action to be executed when the button is tapped. Tapping the button also dismisses the snackbar.</param>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public class ActionConfig(string text, Action action) : BaseActionConfig(action)
    {
        /// <summary>
        /// Gets the text of the action button.
        /// </summary>
        /// <remarks>Required.</remarks>
        public string Text { get; } = text;

        private double? _fontSize;
        /// <summary>
        /// Gets or sets the font size of the action text.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see>
        /// </default>
        public double FontSize
        {
            get => _fontSize ?? DefaultActionSize; 
            set => _fontSize = value;
        }
        
        private TextDecorations? _textDecorations;
        /// <summary>
        /// Gets or sets the <see cref="TextDecorations">TextDecorations</see> of the action text.
        /// </summary>
        /// <default>
        /// <see cref="TextDecorations.None">TextDecorations.None</see>
        /// </default>
        public TextDecorations TextDecorations
        {
            get => _textDecorations ?? DefaultActionTextDecorations; 
            set => _textDecorations = value;
        }
    }

    /// <summary>
    /// User-defined base configuration for actions on a <see cref="IMaterialSnackbar">Snackbar</see>.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public abstract class BaseActionConfig
    {
        private Color? _color;
        /// <summary>
        /// Gets or sets the color of the action text or icon.
        /// </summary>
        /// <default>
        /// Action: [ Light: <see cref="MaterialLightTheme.InversePrimary">MaterialLightTheme.InversePrimary</see> - Dark: <see cref="MaterialDarkTheme.InversePrimary">MaterialDarkTheme.InversePrimary</see> ]
        /// Icon: [ Light: <see cref="MaterialLightTheme.InverseOnSurface">MaterialLightTheme.InverseOnSurface</see> - Dark: <see cref="MaterialDarkTheme.InverseOnSurface">MaterialDarkTheme.InverseOnSurface</see> ]
        /// </default>
        public Color Color
        {
            get => _color ?? (this is IconConfig ? DefaultIconColor : DefaultActionColor); 
            set => _color = value;
        }
        
        private Action? _action;

        /// <summary>
        /// Gets or sets an action to be executed when the action button or icon is tapped.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        /// <remarks>Required for the action button.</remarks>
        public Action? Action
        {
            get => _action; 
            set => _action = value;
        }
        
        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionConfig">BaseActionConfig</see> class.
        /// </summary>
        protected BaseActionConfig() {}

        /// <summary>
        /// Initializes a new instance of the <see cref="BaseActionConfig">BaseActionConfig</see> class with an action.
        /// </summary>
        /// <param name="action">Action to be executed when the action button or icon is tapped.</param>
        protected BaseActionConfig(Action? action)
        {
            Action = action;
        }
    }
}

