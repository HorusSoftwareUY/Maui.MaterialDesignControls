using System.ComponentModel;
using HorusStudio.Maui.MaterialDesignControls.Behaviors;
using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Converters;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Radio buttons let people select one option from a set of options and follow Material Design Guidelines. <see href="https://m3.material.io/components/radio-button/overview">See more</see>.
/// </summary>
/// <remarks>
/// <para>The <see href="horusstudio.maui.materialdesigncontrols.materialviewgroup.md">MaterialViewGroup</see> class allows grouping radio buttons, providing control over the selection type (Single or Multiple), item selection through bindings, and commands that trigger when the selection changes.</para>
/// <para>We reuse some code from the official MAUI repository: <see href="https://github.com/dotnet/maui/blob/7076514d83f7e16ac49838307aefd598b45adcec/src/Controls/src/Core/RadioButton/RadioButton.cs">See here.</see></para>
/// </remarks>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialRadioButton.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialRadioButton
///         TextSide="Left"
///         CheckedChangedCommand="{Binding CheckedChangedCommand}"
///         Text="Radio button 1"/&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var radioButton = new MaterialRadioButton()
/// {
///     Text = "Radio button 1",
///     TextSide = TextSide.Left,
///     CheckedChangedCommand = viewModel.CheckedChangedCommand
/// };
///</code>
///
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/RadioButtonPage.xaml)
///
/// </example>
/// <todoList>
/// * [iOS] FontAttributes doesn't work.
/// * Using a control template doesn't work when defining a custom style for the disabled state.
/// * The Selected property in Appium is not supported when using the AutomationId of this control, just like with the native MAUI control.
/// </todoList>
public class MaterialRadioButton : ContentView, ITouchableView, IGroupableView
{
    #region Attributes
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultStrokeColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary }.GetValueForCurrentTheme<Color>();
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;

    #endregion Attributes

    #region Layout

    private readonly MaterialLabel _label;
    private readonly CustomRadioButton _radioButton;
    private readonly Grid _mainLayout;

    #endregion Layout

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Content">Content</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty ContentProperty = BindableProperty.Create(nameof(Content), typeof(string), typeof(MaterialRadioButton), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="StrokeColor">StrokeColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty StrokeColorProperty = BindableProperty.Create(nameof(StrokeColor), typeof(Color), typeof(MaterialRadioButton), defaultValueCreator: DefaultStrokeColor);

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialRadioButton), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="ControlTemplate">ControlTemplate</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty ControlTemplateProperty = BindableProperty.Create(nameof(ControlTemplate), typeof(ControlTemplate), typeof(MaterialRadioButton), defaultValue: null, propertyChanged: (bindableObject, _, newValue) =>
    {
        if (bindableObject is MaterialRadioButton self && newValue is ControlTemplate)
        {
            self.OnControlTemplateChanged();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="TextColor">TextColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(MaterialRadioButton), defaultValueCreator: DefaultTextColor);
    
    /// <summary>
    /// The backing store for the <see cref="IsChecked">IsChecked</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(nameof(IsChecked), typeof(bool), typeof(MaterialRadioButton), defaultValue: false, defaultBindingMode: BindingMode.TwoWay, propertyChanged: (bindable, _, newValue) =>
    { 
        if(bindable is MaterialRadioButton self && newValue is bool value)
        {
            self.ChangeVisualState();
            
            self.CheckedChanged?.Invoke(self, new CheckedChangedEventArgs(value));
            if (self.CheckedChangedCommand != null && self.CheckedChangedCommand.CanExecute(value))
            {
                self.CheckedChangedCommand.Execute(value);
            }
        }
    });
    
    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(MaterialRadioButton), defaultValue: true, defaultBindingMode: BindingMode.TwoWay, propertyChanged: (bindable, _, newValue) =>
    {
        if(bindable is MaterialRadioButton self && newValue is bool)
        {
            self.ChangeVisualState();
        }
    });

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialRadioButton), defaultValueCreator: DefaultFontFamily);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialRadioButton), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="FontAttributes">FontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(MaterialRadioButton), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialRadioButton), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialRadioButton), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="TextTransform">TextTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextTransformProperty = BindableProperty.Create(nameof(TextTransform), typeof(TextTransform), typeof(MaterialRadioButton), defaultValue: TextTransform.Default);

    /// <summary>
    /// The backing store for the <see cref="TextSide">TextSide</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextSideProperty = BindableProperty.Create(nameof(TextSide), typeof(TextSide), typeof(MaterialRadioButton), defaultValue: TextSide.Right, propertyChanged: (bindable, _, newValue) => 
    { 
        if(bindable is MaterialRadioButton self && newValue is TextSide textSide)
        {
            self.TextSideChanged(textSide);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="Value">Value</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(nameof(Value), typeof(object), typeof(MaterialRadioButton), defaultValue: null, propertyChanged: (bindableObject, oldValue, newValue) => 
    { 
        if(bindableObject is MaterialRadioButton self)
        {
            self.GroupableViewPropertyChanged?.Invoke(self, new GroupableViewPropertyChangedEventArgs(nameof(Value), oldValue, newValue));
        }
    });

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialRadioButton), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialRadioButton));

    /// <summary>
    /// The backing store for the <see cref="CheckedChangedCommand">CheckedChangedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CheckedChangedCommandProperty = BindableProperty.Create(nameof(CheckedChangedCommand), typeof(ICommand), typeof(MaterialRadioButton));
    
    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialRadioButton), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="RadioButton">RadioButton</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public RadioButton InternalRadioButton => _radioButton;

    /// <summary>
    /// Gets the content of the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>This property is read-only because the content is built internally from the radio button and its label. Use <see cref="Text">Text</see> instead.</remarks>
    public new string Content => (string)GetValue(ContentProperty);

    /// <summary>
    /// Gets or sets the text for the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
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
    /// Gets or sets the <see cref="ControlTemplate">template</see> for the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>When a template is set, the label is removed and only the templated radio button is displayed.</remarks>
    public new ControlTemplate ControlTemplate
    {
        get => (ControlTemplate)GetValue(ControlTemplateProperty);
        set => SetValue(ControlTemplateProperty, value);
    }

    /// <summary>
    /// Gets or sets the stroke <see cref="Color">color</see> for the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    public Color StrokeColor
    {
        get => (Color)GetValue(StrokeColorProperty);
        set => SetValue(StrokeColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the text <see cref="Color">color</see> for the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
    /// </default>
    public Color TextColor
    {
        get => (Color)GetValue(TextColorProperty);
        set => SetValue(TextColorProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the radio button is checked.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="false">False</see>
    /// </default>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }
    
    /// <inheritdoc />
    /// <remarks>This property is used internally, and it's recommended to avoid setting it directly.</remarks>
    public bool IsSelected
    {
        get => IsChecked;
        set => IsChecked = value;
    }

    /// <summary>
    /// Gets or sets whether the radio button is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public new bool IsEnabled
    {
        get =>(bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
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
    /// <see cref="MaterialFontTracking.BodyLarge">MaterialFontTracking.BodyLarge</see>
    /// </default>
    public double CharacterSpacing
    {
        get => (double)GetValue(CharacterSpacingProperty);
        set => SetValue(CharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the text style of the label.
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
    /// Gets or sets whether the label reflects the text scaling preferences set in the operating system.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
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
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see> / Tablet: 19 - Phone: 16
    /// </default>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the casing of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextTransform.Default">TextTransform.Default</see>
    /// </default>
    public TextTransform TextTransform
    {
        get => (TextTransform)GetValue(TextTransformProperty);
        set => SetValue(TextTransformProperty, value);
    }

    /// <summary>
    /// Gets or sets the side of the radio button where the label is displayed.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextSide.Right">TextSide.Right</see>
    /// </default>
    public TextSide TextSide
    {
        get => (TextSide)GetValue(TextSideProperty);
        set => SetValue(TextSideProperty, value);
    }

    /// <summary>
    /// Gets or sets the value of the radio button.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialRadioButton.Text">MaterialRadioButton.Text</see>
    /// </default>
    /// <remarks>If a value is not explicitly set, the control will use the value of the <see cref="MaterialRadioButton.Text">Text</see> property if set or the <see cref="Element.Id">Id</see> property as its default.</remarks>
    public object Value
    {
        get => GetValue(ValueProperty) ?? (!string.IsNullOrEmpty(Text) ? Text : Id);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets an animation to be executed when the radio button is touched.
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
    /// Gets or sets a custom animation to be executed when the radio button is touched.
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
    /// Gets or sets the command to invoke when the <see cref="IsChecked">IsChecked</see> value changes.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>
    /// This property is used to associate a command with an instance of a radio button.
    /// This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.
    /// The command runs whenever <see cref="IsChecked">IsChecked</see> changes, including when it is set in code, and only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>.
    /// The command parameter is of type <see cref="bool">bool</see> and corresponds to the value of the <see cref="IsChecked">IsChecked</see> property.
    /// </remarks>
    public ICommand CheckedChangedCommand
    {
        get => (ICommand)GetValue(CheckedChangedCommandProperty);
        set => SetValue(CheckedChangedCommandProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    ///
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The internal <see cref="RadioButton">RadioButton</see> control uses the same <see cref="AutomationId">AutomationId</see> value.
    /// - The radio button's text label uses the identifier "{AutomationId}_Text".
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
    /// Initializes a new instance of the <see cref="MaterialRadioButton">MaterialRadioButton</see> class.
    /// </summary>
    public MaterialRadioButton()
    {
        _mainLayout = new()
        {
            Margin = new Thickness(0),
            VerticalOptions = LayoutOptions.Center,
            RowDefinitions = new()
            {
                new RowDefinition()
                {
                    Height = GridLength.Star
                }
            },
            ColumnDefinitions = new()
            {
                new ColumnDefinition()
                {
                    Width = GridLength.Star
                }
            }
        };

        _radioButton = new()
        {
            Margin = new Thickness(0),
            GroupName = Guid.NewGuid().ToString(),
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center,
            Padding = new Thickness(0),
            MinimumHeightRequest = 20,
            MinimumWidthRequest = 20,
            InputTransparent = true
        };
        _radioButton.CheckedChanged += RadioButton_CheckedChanged;
        _radioButton.SetValue(Grid.RowProperty, 0);
        _radioButton.SetValue(Grid.ColumnProperty, 0);

        _mainLayout.Children.Add(_radioButton);
        
        _radioButton.SetBinding(RadioButton.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _radioButton.SetBinding(RadioButton.IsCheckedProperty, new Binding(nameof(IsChecked), source: this));
        _radioButton.SetBinding(RadioButton.ValueProperty, new Binding(nameof(Value), source: this));
        _radioButton.SetBinding(RadioButton.ControlTemplateProperty, new Binding(nameof(ControlTemplate), source: this));
        _radioButton.SetBinding(CustomRadioButton.StrokeColorProperty, new Binding(nameof(StrokeColor), source: this));
        _radioButton.SetBinding(RadioButton.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));
        
        _label = new()
        {
            TextColor = TextColor,
            Text = Text,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center
        };
        _label.SetValue(Grid.RowProperty, 0);
        _label.SetValue(Grid.ColumnProperty, 1);

        _label.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(Text), source: this));
        _label.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _label.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _label.SetBinding(MaterialLabel.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        _label.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _label.SetBinding(MaterialLabel.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        _label.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _label.SetBinding(MaterialLabel.TextTransformProperty, new Binding(nameof(TextTransform), source: this));
        _label.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "Text"));

        TextSideChanged(TextSide);

        Behaviors.Add(new TouchBehavior());

        base.Content = _mainLayout;
    }

    #endregion Constructors

    #region ITouchable

    /// <inheritdoc />
    public void OnTouch(TouchEventType gestureType)
    {
        // Animate before the IsEnabled check: a control disabled while pressed must still come back from the
        // press animation. The manager skips the press animation when disabled, and a release without a press
        // does nothing.
        TouchAnimationManager.Animate(this, gestureType);
        if (!IsEnabled) return;
        
        Touch?.Invoke(this, new TouchEventArgs(gestureType));
        
        if (gestureType == TouchEventType.Released)
        {
            if (GroupableViewPropertyChanged != null)
            {
                GroupableViewPropertyChanged.Invoke(this, new GroupableViewPropertyChangedEventArgs(nameof(IsSelected), IsChecked, !IsChecked));
            }
            else
            {
                IsChecked = !IsChecked;
            }
        }
    }

    #endregion ITouchable

    #region Events

    /// <inheritdoc />
    public event EventHandler<GroupableViewPropertyChangedEventArgs>? GroupableViewPropertyChanged;

    /// <summary>
    /// Occurs when the <see cref="IsChecked">IsChecked</see> value changes, including when it is set in code.
    /// </summary>
    public event EventHandler<CheckedChangedEventArgs>? CheckedChanged;
    
    /// <summary>
    /// Occurs when the radio button is touched, while it is enabled.
    /// </summary>
    public event EventHandler<TouchEventArgs>? Touch;

    #endregion Events

    #region Methods
    
    private void RadioButton_CheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        IsChecked = e.Value;
    }

    private void OnControlTemplateChanged()
    {
        _mainLayout.Children.Clear();
        _mainLayout.ColumnDefinitions = new()
                {
                    new()
                    {
                        Width = GridLength.Star
                    }
                };

        _radioButton.SetValue(Grid.ColumnProperty, 0);
        _mainLayout.Children.Add(_radioButton);
        _radioButton.IsControlTemplateByDefault = false;
    }

    private void TextSideChanged(TextSide textSide)
    {
        switch (textSide)
        {
            case TextSide.Left:
                _mainLayout.Children.Clear();
                _mainLayout.ColumnDefinitions = new()
                {
                    new()
                    {
                        Width = GridLength.Star
                    },
                    new()
                    {
                        Width = GridLength.Auto
                    }
                };

                _radioButton.SetValue(Grid.ColumnProperty, 1);

                _label.SetValue(Grid.ColumnProperty, 0);

                _mainLayout.Children.Add(_label);
                _mainLayout.Children.Add(_radioButton);
                break;
            case TextSide.Right:
                _mainLayout.Children.Clear();
                _mainLayout.ColumnDefinitions = new()
                {
                    new()
                    {
                        Width = GridLength.Auto
                    },
                    new()
                    {
                        Width = GridLength.Star
                    }
                };
                _radioButton.SetValue(Grid.ColumnProperty, 0);

                _label.SetValue(Grid.ColumnProperty, 1);

                _mainLayout.Children.Add(_radioButton);
                _mainLayout.Children.Add(_label);
                break;
        }
    }

    /// <inheritdoc />
    protected override void ChangeVisualState()
    {
        if (!IsEnabled)
        {
            VisualStateManager.GoToState(this, RadioButtonCommonStates.Disabled);
        }
        else if (IsChecked)
        {
            VisualStateManager.GoToState(this, RadioButtonCommonStates.Checked);
        }
        else
        {
            VisualStateManager.GoToState(this, RadioButtonCommonStates.Unchecked);
        }
    }
    
    #endregion Methods

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialRadioButtonStyles();
        return resourceDictionary.Values.OfType<Style>();
    }
    #endregion Styles
}

/// <summary>
/// Defines the visual state names used by <see cref="MaterialRadioButton">MaterialRadioButton</see>.
/// </summary>
public class RadioButtonCommonStates : VisualStateManager.CommonStates
{
    /// <summary>The radio button is enabled and checked.</summary>
    public const string Checked = "Checked";
    /// <summary>The radio button is enabled and unchecked.</summary>
    public const string Unchecked = "Unchecked";
}