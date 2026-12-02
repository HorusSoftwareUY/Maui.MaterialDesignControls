using System.Windows.Input;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Selections allow users to fire a pick action and display a selected value in a Picker-based experience.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSelection.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialSelection
///         Command="{Binding TapCommand}"
///         CommandParameter="User selection"
///         Label="User"
///         LeadingIconSource="ic_floating.png"
///         Placeholder="Select user"
///         Text="{Binding SelectedText}" /&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var selection = new MaterialSelection
/// {
///         Command = TapCommand,
///         CommandParameter = "User selection",
///         Label = "User",
///         LeadingIconSource = "ic_floating.png",
///         Placeholder = "Select user",
///         Text = SelectedText
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SelectionPage.xaml)
/// 
/// </example>
public class MaterialSelection : MaterialInputBase
{
    #region Layout

    private readonly MaterialLabel _label;

    #endregion Layout

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialSelection">MaterialSelection</see> class.
    /// </summary>
    public MaterialSelection()
    {
        _label = new MaterialLabel
        {
            HorizontalOptions = LayoutOptions.Fill,
            HeightRequest = -1.0
        };

        _label.SetBinding(MaterialLabel.HorizontalTextAlignmentProperty, new Binding(nameof(HorizontalTextAlignment), source: this));
        _label.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _label.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(Text), source: this));
        _label.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _label.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _label.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        InputTapCommand = new Command(() => Focus());
        LeadingIconCommand = new Command(() => Focus());
        TrailingIconCommand = new Command(() => Focus());

        Content = _label;
    }

    #endregion Constructor

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialSelection), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// The backing store for the <see cref="Command">Command</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(MaterialSelection), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="CommandParameter">CommandParameter</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(nameof(CommandParameter), typeof(object), typeof(MaterialSelection), defaultValue: null);

    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Gets or sets the text displayed as the content of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }


    /// <summary>
    /// Gets or sets the command to invoke when the selection is tapped (on the input or on its icons) or when <see cref="Focus">Focus</see> is called.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>The command runs only when the control is enabled and <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>. Use it to open your picker and then update <see cref="Text">Text</see>.</remarks>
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
    public object CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    #endregion Properties

    #region Methods
    
    /// <inheritdoc />
    protected override void SetControlIsEnabled() {}
    
    /// <inheritdoc />
    protected override void OnControlAppearing() {}
    
    /// <inheritdoc />
    protected override void OnControlDisappearing() {}

    /// <inheritdoc />
    protected override void SetControlTemplate(MaterialInputType type)
    {
#if ANDROID
        var hOffset = 4;
        var vOffset = 2;
        switch (type)
        {
            case MaterialInputType.Filled:
                _label.Margin = new Thickness(hOffset, 0, 0, vOffset);
                break;
            case MaterialInputType.Outlined:
                _label.Margin = new Thickness(hOffset, 0, 0, 0);
                break;
        }
#endif
    }

    /// <summary>
    /// Executes <see cref="Command">Command</see> with <see cref="CommandParameter">CommandParameter</see>, if the control is enabled and the command can execute.
    /// The control does not keep the focus: <see cref="MaterialInputBase.IsFocused">IsFocused</see> is set to <see langword="false"/>.
    /// </summary>
    /// <returns><see langword="true"/> if the command was executed; otherwise, <see langword="false"/>.</returns>
    public new bool Focus()
    {
        IsFocused = false;
        if (IsEnabled && (Command?.CanExecute(CommandParameter) ?? false))
        {
            Command.Execute(CommandParameter);
            return true;
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Sets <see cref="MaterialInputBase.IsFocused">IsFocused</see> to <see langword="false"/>.
    /// </summary>
    public new void Unfocus()
    {
        IsFocused = false;
    }

    #endregion Methods

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialSelectionStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}
