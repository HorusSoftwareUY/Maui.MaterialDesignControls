using System.Windows.Input;
#if ANDROID
using Microsoft.Maui.Handlers;
#endif

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Time pickers let users select a time. They typically appear in forms and dialogs and, partially, follow Material Design Guidelines. <see href="https://m3.material.io/components/time-pickers/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialTimePicker.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialTimePicker
///    Placeholder="Creation time" /&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var timePicker = new MaterialTimePicker
/// {
///     Placeholder = "Creation time"
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/TimePickerPage.xaml)
/// 
/// </example>
/// <todoList>
/// * [iOS] FontAttributes doesn't work
/// * [iOS] Horizontal text alignment doesn't work when there is a time selected
/// * [Android] Use the colors defined in Material in the time picker dialog
/// * [macOS] Doesn't respond when the control area is tapped
/// * [macOS] HorizontalTextAlignment is not supported
/// </todoList>
public class MaterialTimePicker : MaterialInputBase
{
    #region Attributes

    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyLarge;

    #endregion Attributes

    #region Layout

    private readonly CustomTimePicker? _timePicker;

    #endregion Layout

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialTimePicker">MaterialTimePicker</see> class.
    /// </summary>
    public MaterialTimePicker()
    {
        _timePicker = new CustomTimePicker
        {
            HorizontalOptions = LayoutOptions.Fill,
            IsVisible = false
        };

        _timePicker.SetBinding(TimePicker.TimeProperty, new Binding(nameof(Time), source: this));
        _timePicker.SetBinding(TimePicker.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _timePicker.SetBinding(TimePicker.FormatProperty, new Binding(nameof(Format), source: this));
        _timePicker.SetBinding(TimePicker.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _timePicker.SetBinding(TimePicker.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _timePicker.SetBinding(TimePicker.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _timePicker.SetBinding(TimePicker.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        _timePicker.SetBinding(TimePicker.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        _timePicker.SetBinding(CustomTimePicker.HorizontalTextAlignmentProperty, new Binding(nameof(HorizontalTextAlignment), source: this));
        _timePicker.SetBinding(TimePicker.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));
        
        InputTapCommand = new Command(() => Focus());
        LeadingIconCommand = new Command(() => Focus());
        TrailingIcon = MaterialIcon.TimePicker;
        TrailingIconCommand = new Command(() => Focus());
        Content = _timePicker;
    }

    #endregion Constructor

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialTimePicker), defaultValue: null);

#nullable enable
    /// <summary>
    /// The backing store for the <see cref="Time">Time</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TimeProperty = BindableProperty.Create(nameof(Time), typeof(TimeSpan?), typeof(MaterialTimePicker), defaultBindingMode: BindingMode.TwoWay, defaultValue: null, propertyChanged:
    (bindable, oldValue, newValue) =>
    {
        var self = (MaterialTimePicker)bindable;
        self.OnTimeChanged(oldValue as TimeSpan?, newValue as TimeSpan?);
    });
#nullable disable

    /// <summary>
    /// The backing store for the <see cref="Format">Format</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FormatProperty = BindableProperty.Create(nameof(Format), typeof(string), typeof(MaterialTimePicker), defaultValue: MaterialFormat.TimeFormat);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialTimePicker), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialTimePicker), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="TimeSelectedCommand">TimeSelectedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TimeSelectedCommandProperty = BindableProperty.Create(nameof(TimeSelectedCommand), typeof(ICommand), typeof(MaterialTimePicker));

    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="TimePicker">TimePicker</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public TimePicker InternalTimePicker => _timePicker;

    /// <summary>
    /// Gets or sets the text displayed as the content of the input. It is set by the control from <see cref="Time">Time</see> and <see cref="Format">Format</see>, and cannot be changed by the user.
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

#nullable enable
    /// <summary>
    /// Gets or sets the selected time. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// If the picker loses focus while no time is set, the time shown by the native picker is assigned.
    /// </remarks>
    public TimeSpan? Time
    {
        get => (TimeSpan?)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }
#nullable disable

    /// <summary>
    /// Gets or sets the format of the time displayed to the user. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFormat.TimeFormat">MaterialFormat.TimeFormat</see>: t (e.g. 2:30 PM)
    /// </default>
    /// <remarks>
    /// The format is applied as a <c>DateTime</c> format, like the native time picker does.
    /// <c>TimeSpan</c> formats with escaped separators (e.g. <c>hh\:mm</c>) and the <c>TimeSpan</c> standard formats <c>c</c>, <c>g</c> and <c>G</c> also work.
    /// An invalid format falls back to <c>t</c>.
    /// </remarks>
    public string Format
    {
        get => (string)GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the font of this time picker scales automatically according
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
    /// Gets or sets the number of device-independent units between characters of the text displayed by the time picker.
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
    /// Gets or sets the command to invoke when the selected time changes. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// The command is executed with a <see langword="null"/> parameter.
    /// </remarks>
    public ICommand TimeSelectedCommand
    {
        get => (ICommand)GetValue(TimeSelectedCommandProperty);
        set => SetValue(TimeSelectedCommandProperty, value);
    }
    
    #endregion Properties

    #region Events

    /// <summary>
    /// Occurs when the selected time changes.
    /// </summary>
    public event EventHandler<TimeSelectedEventArgs> TimeSelected;
    
    #endregion Events

    #region Methods

    /// <inheritdoc />
    protected override void SetControlTemplate(MaterialInputType type)
    {
#if ANDROID
        if (_timePicker == null)
        {
            return;
        }

        var hOffset = 4;
        var vOffset = 2;
        switch (type)
        {
            case MaterialInputType.Filled:
                _timePicker.VerticalOptions = LayoutOptions.Center;
                _timePicker.Margin = new Thickness(hOffset, 0, 0, vOffset);
                break;
            case MaterialInputType.Outlined:
                _timePicker.VerticalOptions = LayoutOptions.Center;
                _timePicker.Margin = new Thickness(hOffset, 0, 0, 0);
                break;
        }
#endif
    }

    /// <inheritdoc />
    protected override void SetControlIsEnabled()
    {
        if (_timePicker != null)
        {
            _timePicker.IsEnabled = IsEnabled;
        }
    }

    /// <inheritdoc />
    protected override void OnControlAppearing()
    {
        if (_timePicker == null)
        {
            return;
        }
        
        // Setup events/animations
        _timePicker.Focused += ContentFocusChanged;
        _timePicker.Unfocused += ContentFocusChanged;
    }

    /// <inheritdoc />
    protected override void OnControlDisappearing()
    {
        if (_timePicker == null)
        {
            return;
        }
        
        // Cleanup events/animations
        _timePicker.Focused -= ContentFocusChanged;
        _timePicker.Unfocused -= ContentFocusChanged;
    }
    
    /// <inheritdoc />
    protected override void ContentFocusChanged(object sender, FocusEventArgs e)
    {
        base.ContentFocusChanged(sender, e);
        
        if (!IsFocused && _timePicker != null && !_timePicker.CustomTime.HasValue)
        {
            // Set the default date if the user doesn't select anything
            Time = _timePicker.InternalTime;
        }
    }
    
    private void OnTimeChanged(TimeSpan? oldValue, TimeSpan? newValue)
    {
        if (_timePicker == null)
        {
            return;
        }
        
        _timePicker.CustomTime = newValue;
        _timePicker.IsVisible = newValue is not null;
        Text = FormatTime(newValue, Format);
        _timePicker.SetBinding(TimePicker.FormatProperty, new Binding(nameof(Format), source: this));
        if (TimeSelectedCommand?.CanExecute(null) ?? false)
        {
            TimeSelectedCommand?.Execute(null);
        }                               
        TimeSelected?.Invoke(this, new TimeSelectedEventArgs(oldValue, newValue));
    }

    /// <summary>
    /// Formats the time with <see cref="Format">Format</see>, using DateTime semantics like the native time picker does
    /// (the default <c>t</c> shows e.g. "2:30 PM"). TimeSpan formats keep working: those with escaped separators
    /// (e.g. <c>hh\:mm</c>) and the TimeSpan standard formats <c>c</c>, <c>g</c> and <c>G</c>.
    /// </summary>
    private static string FormatTime(TimeSpan? time, string format)
    {
        if (time is null)
        {
            return string.Empty;
        }

        var isTimeSpanFormat = format is "c" or "g" or "G" || (format?.Contains('\\') ?? false);
        if (isTimeSpanFormat && TryFormat(() => time.Value.ToString(format), out var timeSpanText))
        {
            return timeSpanText;
        }

        var dateTime = DateTime.Today.Add(time.Value);
        if (TryFormat(() => dateTime.ToString(format), out var dateTimeText))
        {
            return dateTimeText;
        }

        Utils.Logger.Debug($"Invalid time format '{format}', using the default one");
        return dateTime.ToString(MaterialFormat.DefaultTimeFormat);
    }

    private static bool TryFormat(Func<string> format, out string text)
    {
        try
        {
            text = format();
            return true;
        }
        catch (FormatException)
        {
            text = string.Empty;
            return false;
        }
    }

    /// <summary>
    /// Attempts to set focus to this element.
    /// </summary>
    /// <returns><see langword="true"/> if the focus was set to this element or the picker dialog was opened; <see langword="false"/> otherwise, for example when the picker is disabled.</returns>
    public new bool Focus()
    {
        if (_timePicker != null && IsEnabled)
        {
#if ANDROID
            var handler = _timePicker.Handler as ITimePickerHandler;
            handler?.PlatformView.PerformClick();
            return true;
#elif IOS || MACCATALYST
            return _timePicker.Focus();
#endif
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
        if (_timePicker != null)
        {
            _timePicker.Unfocus();
        }
    }

    #endregion Methods

    #region Styles
    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialTimePickerStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}
