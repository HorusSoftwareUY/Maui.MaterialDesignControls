using System.Windows.Input;

#if ANDROID
using Android.App;
#endif

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Multiline text fields let users enter multiline text into a UI and follow Material Design Guidelines. <see href="https://m3.material.io/components/text-fields/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialMultilineTextField.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialMultilineTextField
///     Placeholder="Enter text here" /&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var multilineTextField = new MaterialMultilineTextField
/// {
///     Placeholder = "Enter text here"
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/MultilineTextFieldPage.xaml)
/// 
/// </example>
/// <todoList>
/// * [iOS] FontAttributes doesn't work
/// * HeightRequest is reset when the text changes while AutoSize is TextChanges (default). Set AutoSize to Disabled to keep a fixed height.
/// * VerticalTextAlignment doesn't work
/// </todoList>
public class MaterialMultilineTextField : MaterialInputBase
{
    #region Attributes

    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCursorColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary }.GetValueForCurrentTheme<Color>();

    #endregion Attributes

    #region Layout

    private readonly CustomEditor? _editor;

    #endregion Layout

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialMultilineTextField">MaterialMultilineTextField</see> class.
    /// </summary>
    public MaterialMultilineTextField()
    {
        _editor = new CustomEditor
        {
            HorizontalOptions = LayoutOptions.Fill,
            HeightRequest = -1.0
        };

        _editor.SetBinding(Editor.HorizontalTextAlignmentProperty, new Binding(nameof(HorizontalTextAlignment), source: this));
        _editor.SetBinding(Editor.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _editor.SetBinding(Editor.TextProperty, new Binding(nameof(Text), source: this));
        _editor.SetBinding(Editor.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _editor.SetBinding(Editor.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _editor.SetBinding(InputView.KeyboardProperty, new Binding(nameof(Keyboard), source: this));
        _editor.SetBinding(InputView.TextTransformProperty, new Binding(nameof(TextTransform), source: this));
        _editor.SetBinding(InputView.MaxLengthProperty, new Binding(nameof(MaxLength), source: this));
        _editor.SetBinding(Editor.CursorPositionProperty, new Binding(nameof(CursorPosition), source: this));
        _editor.SetBinding(Editor.VerticalTextAlignmentProperty, new Binding(nameof(VerticalTextAlignment), source: this));
        _editor.SetBinding(Editor.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _editor.SetBinding(Editor.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        _editor.SetBinding(Editor.IsTextPredictionEnabledProperty, new Binding(nameof(IsTextPredictionEnabled), source: this));
        _editor.SetBinding(InputView.IsSpellCheckEnabledProperty, new Binding(nameof(IsSpellCheckEnabled), source: this));
        _editor.SetBinding(Editor.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        _editor.SetBinding(InputView.IsReadOnlyProperty, new Binding(nameof(IsReadOnly), source: this));
        _editor.SetBinding(CustomEditor.CursorColorProperty, new Binding(nameof(CursorColor), source: this));
        _editor.SetBinding(Editor.AutoSizeProperty, new Binding(nameof(AutoSize), source: this));
        _editor.SetBinding(Editor.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));

        InputTapCommand = new Command(() => Focus());
        LeadingIconCommand = new Command(() => Focus());
        TrailingIconCommand = new Command(() => Focus());

        Content = _editor;
    }

    #endregion Constructor

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialMultilineTextField), defaultBindingMode: BindingMode.TwoWay);

    /// <summary>
    /// The backing store for the <see cref="Keyboard">Keyboard</see> bindable property.
    /// </summary>
    public static readonly BindableProperty KeyboardProperty = BindableProperty.Create(nameof(Keyboard), typeof(Keyboard), typeof(MaterialMultilineTextField), defaultValue: Keyboard.Text);

    /// <summary>
    /// The backing store for the <see cref="TextTransform">TextTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextTransformProperty = BindableProperty.Create(nameof(TextTransform), typeof(TextTransform), typeof(MaterialMultilineTextField), defaultValue: TextTransform.Default);

    /// <summary>
    /// The backing store for the <see cref="MaxLength">MaxLength</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(nameof(MaxLength), typeof(int), typeof(MaterialMultilineTextField), defaultValue: Int32.MaxValue);

    /// <summary>
    /// The backing store for the <see cref="CursorPosition">CursorPosition</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CursorPositionProperty = BindableProperty.Create(nameof(CursorPosition), typeof(int), typeof(MaterialMultilineTextField), defaultValue: 0);

    /// <summary>
    /// The backing store for the <see cref="TextChangedCommand">TextChangedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextChangedCommandProperty = BindableProperty.Create(nameof(TextChangedCommand), typeof(ICommand), typeof(MaterialMultilineTextField), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="VerticalTextAlignment">VerticalTextAlignment</see> bindable property.
    /// </summary>
    public static readonly BindableProperty VerticalTextAlignmentProperty = BindableProperty.Create(nameof(VerticalTextAlignment), typeof(TextAlignment), typeof(MaterialMultilineTextField), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialMultilineTextField), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="IsTextPredictionEnabled">IsTextPredictionEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsTextPredictionEnabledProperty = BindableProperty.Create(nameof(IsTextPredictionEnabled), typeof(bool), typeof(MaterialMultilineTextField), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="IsSpellCheckEnabled">IsSpellCheckEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsSpellCheckEnabledProperty = BindableProperty.Create(nameof(IsSpellCheckEnabled), typeof(bool), typeof(MaterialMultilineTextField), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialMultilineTextField), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="IsReadOnly">IsReadOnly</see> bindable property.
    /// </summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(nameof(IsReadOnly), typeof(bool), typeof(MaterialMultilineTextField), defaultValue: false);

    /// <summary>
    /// The backing store for the <see cref="CursorColor">CursorColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CursorColorProperty = BindableProperty.Create(nameof(CursorColor), typeof(Color), typeof(MaterialMultilineTextField), defaultValueCreator: DefaultCursorColor);

    /// <summary>
    /// The backing store for the <see cref="AutoSize">AutoSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty AutoSizeProperty = BindableProperty.Create(nameof(AutoSize), typeof(EditorAutoSizeOption), typeof(MaterialMultilineTextField), defaultValue: EditorAutoSizeOption.TextChanges, propertyChanged: (bindableObject, _, newValue) => 
    {
        if (bindableObject is MaterialMultilineTextField self && newValue is EditorAutoSizeOption autoSizeOption)
        {
            self.UpdateEditorHeight(autoSizeOption);
        }
    });

    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="Editor">Editor</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public Editor? InternalEditor => _editor;

    /// <summary>
    /// Gets or sets the text displayed as the content of the input.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Gets or sets the keyboard type of the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Keyboard.Text">Keyboard.Text</see>
    /// </default>
    public Keyboard Keyboard
    {
        get => (Keyboard)GetValue(KeyboardProperty);
        set => SetValue(KeyboardProperty, value);
    }

    /// <summary>
    /// Gets or sets the text transform applied to the input text. This is a bindable property.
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
    /// Gets or sets the maximum length of the input text. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="Int32.MaxValue">Int32.MaxValue</see>
    /// </default>
    public int MaxLength
    {
        get => (int)GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>
    /// Gets or sets the cursor position of the input. This is a bindable property.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    public int CursorPosition
    {
        get => (int)GetValue(CursorPositionProperty);
        set => SetValue(CursorPositionProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the text changes. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>The command is executed with a <see langword="null"/> parameter.</remarks>
    public ICommand TextChangedCommand
    {
        get => (ICommand)GetValue(TextChangedCommandProperty);
        set => SetValue(TextChangedCommandProperty, value);
    }

    /// <summary>
    /// Gets or sets the vertical text alignment. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextAlignment.Start">TextAlignment.Start</see>
    /// </default>
    public TextAlignment VerticalTextAlignment
    {
        get => (TextAlignment)GetValue(VerticalTextAlignmentProperty);
        set => SetValue(VerticalTextAlignmentProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the font of this multiline text field scales automatically according
    /// to the operating system settings. This is a bindable property.
    /// </summary>
    /// <default>
    /// True
    /// </default>
    /// <remarks>
    /// Typically this should always be enabled for accessibility reasons.
    /// </remarks>
    public bool FontAutoScalingEnabled
    {
        get => (bool)GetValue(FontAutoScalingEnabledProperty);
        set => SetValue(FontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether text prediction and automatic text correction are enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// True
    /// </default>
    public bool IsTextPredictionEnabled
    {
        get => (bool)GetValue(IsTextPredictionEnabledProperty);
        set => SetValue(IsTextPredictionEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets whether spell checking is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// False
    /// </default>
    public bool IsSpellCheckEnabled
    {
        get => (bool)GetValue(IsSpellCheckEnabledProperty);
        set => SetValue(IsSpellCheckEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of device-independent units between characters of the text displayed by the multiline text field.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontTracking.BodyLarge">MaterialFontTracking.BodyLarge</see>: 0.5
    /// </default>
    public double CharacterSpacing
    {
        get => (double)GetValue(CharacterSpacingProperty);
        set => SetValue(CharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the user is prevented from modifying the text.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// False
    /// </default>
    /// <remarks>
    /// Unlike <see cref="MaterialInputBase.IsEnabled">IsEnabled</see>, this property does not alter the visual appearance of the control. While it is <see langword="true"/>, <c>Focus()</c> returns <see langword="false"/>.
    /// </remarks>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>
    /// Gets or sets the color of the cursor (caret).
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    /// <remarks>
    /// This property only works on iOS, Mac Catalyst and Android API 29 or later.
    /// </remarks>
    public Color CursorColor
    {
        get => (Color)GetValue(CursorColorProperty);
        set => SetValue(CursorColorProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the multiline text field changes size to accommodate
    /// input as the user enters it. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="EditorAutoSizeOption.TextChanges">EditorAutoSizeOption.TextChanges</see>
    /// </default>
    /// <remarks>
    /// While it is <see cref="EditorAutoSizeOption.TextChanges">EditorAutoSizeOption.TextChanges</see>, <see cref="MaterialInputBase.HeightRequest">HeightRequest</see> is reset every time the text changes. Set it to <see cref="EditorAutoSizeOption.Disabled">EditorAutoSizeOption.Disabled</see> to keep a fixed height.
    /// </remarks>
    public EditorAutoSizeOption AutoSize
    {
        get => (EditorAutoSizeOption)GetValue(AutoSizeProperty);
        set => SetValue(AutoSizeProperty, value);
    }

    #endregion Properties

    #region Events

    /// <summary>
    /// Occurs when the text of the input changes.
    /// </summary>
    public event EventHandler? TextChanged;
    
    #endregion Events

    #region Methods

    private void TxtEditor_TextChanged(object? sender, TextChangedEventArgs e)
    {
        var invokeTextChanged = true;

        if (_editor?.Text != null)
        {
            if (TextTransform == TextTransform.Lowercase)
            {
                invokeTextChanged = _editor.Text.Where(char.IsLetter).All(char.IsLower);
            }
            else if (TextTransform == TextTransform.Uppercase)
            {
                invokeTextChanged = _editor.Text.Where(char.IsLetter).All(char.IsUpper);
            }
        }

        if (invokeTextChanged)
        {
            TextChangedCommand?.Execute(null);
            TextChanged?.Invoke(this, e);
        }

        UpdateEditorHeight(AutoSize);
    }

    /// <inheritdoc />
    protected override void SetControlTemplate(MaterialInputType type)
    {
        if (_editor == null) return;

#if ANDROID
        var horizontalOffset = 3;
        var verticalOffset = -7.5;
#elif IOS || MACCATALYST
        var horizontalOffset = -5;
        var verticalOffset = -5;
#endif
        switch (type)
        {
            case MaterialInputType.Filled:
                _editor.VerticalOptions = LayoutOptions.End;
#if ANDROID
                _editor.Margin = new Thickness(horizontalOffset, 0, 0, verticalOffset);
#elif IOS || MACCATALYST
                if (HeightRequest <= DefaultHeightRequest)
                    _editor.Margin = new Thickness(horizontalOffset, (-1)*verticalOffset, 0, verticalOffset);
#endif
                break;
            case MaterialInputType.Outlined:
                _editor.VerticalOptions = LayoutOptions.Center;
#if ANDROID
                _editor.Margin = new Thickness(horizontalOffset, verticalOffset, 0, verticalOffset);
#elif IOS || MACCATALYST
                if (HeightRequest <= DefaultHeightRequest)
                    _editor.Margin = new Thickness(horizontalOffset, verticalOffset, 0, verticalOffset);
#endif
                break;
        }
    }

    /// <inheritdoc />
    protected override void SetControlIsEnabled()
    {
        if (_editor != null)
            _editor.IsEnabled = IsEnabled;
    }

    /// <inheritdoc />
    protected override void OnControlAppearing()
    {
        if (_editor == null)
        {
            return;
        }
        
        // Setup events/animations
        _editor.Focused += ContentFocusChanged;
        _editor.Unfocused += ContentFocusChanged;
        _editor.TextChanged += TxtEditor_TextChanged;
    }

    /// <inheritdoc />
    protected override void OnControlDisappearing()
    {
        if (_editor == null)
        {
            return;
        }
        
        // Cleanup events/animations
        _editor.Focused -= ContentFocusChanged;
        _editor.Unfocused -= ContentFocusChanged;
        _editor.TextChanged -= TxtEditor_TextChanged;
    }
    
    private void UpdateEditorHeight(EditorAutoSizeOption autoSizeOption)
    {
        if (autoSizeOption == EditorAutoSizeOption.TextChanges)
        {
            this.HeightRequest = -1.0;
            this.InvalidateMeasure();
        }
    }

    /// <summary>
    /// Attempts to set focus to this element.
    /// </summary>
    /// <returns><see langword="true"/> if the keyboard focus was set to this element; <see langword="false"/> otherwise, for example when <see cref="IsReadOnly">IsReadOnly</see> is <see langword="true"/>.</returns>
    public new bool Focus()
    {
        if (_editor != null && !IsReadOnly)
        {
            return _editor.Focus();
        }
        else
        {
            return false;
        }
    }

    /// <summary>
    /// Unsets keyboard focus on this element.
    /// </summary>
    public new void Unfocus()
    {
        if (_editor != null)
        {
            _editor.Unfocus();

#if ANDROID
            var view = _editor?.Handler?.PlatformView as Android.Views.View;
            Platform.CurrentActivity?.HideKeyboard(view);
#endif
        }
    }

    #endregion Methods

    #region Styles
    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialMultilineTextFieldStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}
