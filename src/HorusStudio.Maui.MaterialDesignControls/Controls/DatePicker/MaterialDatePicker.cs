using System.Windows.Input;
#if ANDROID
using Microsoft.Maui.Handlers;
#endif

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Date Pickers let users select a date. They typically appear in forms and dialogs and, partially, follow Material Design Guidelines. <see href="https://m3.material.io/components/date-pickers/overview">See more</see>.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialDatePicker.gif</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialDatePicker
///     Placeholder="Creation date" /&gt;
/// </xaml>
/// </code>
/// 
/// <h3>C# sample</h3>
/// <code>
/// var datePicker = new MaterialDatePicker
/// {
///     Placeholder = "Creation date"
/// };
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/DatePickerPage.xaml)
/// 
/// </example>
/// <todoList>
/// * [iOS] FontAttributes doesn't work
/// * [iOS] Horizontal text alignment doesn't work when there is a date selected
/// * [Android] Use the colors defined in Material in the date picker dialog
/// * [macOS] Doesn't respond when the control area is tapped
/// * [macOS] HorizontalTextAlignment is not supported
/// </todoList>
public class MaterialDatePicker : MaterialInputBase
{
    #region Attributes

    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyLarge;

    #endregion Attributes

    #region Layout

    private readonly CustomDatePicker? _datePicker;
    private bool _isApplyingDateRange;

    #endregion Layout

    #region Constructor

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialDatePicker">MaterialDatePicker</see> class.
    /// </summary>
    public MaterialDatePicker()
    {
        _datePicker = new CustomDatePicker
        {
            HorizontalOptions = LayoutOptions.Fill,
            IsVisible = false
        };

        _datePicker.SetBinding(DatePicker.DateProperty, new Binding(nameof(Date), source: this));
        _datePicker.SetBinding(DatePicker.TextColorProperty, new Binding(nameof(TextColor), source: this));
        _datePicker.SetBinding(DatePicker.MinimumDateProperty, new Binding(nameof(MinimumDate), source: this));
        _datePicker.SetBinding(DatePicker.MaximumDateProperty, new Binding(nameof(MaximumDate), source: this));
        _datePicker.SetBinding(DatePicker.FormatProperty, new Binding(nameof(Format), source: this));
        _datePicker.SetBinding(DatePicker.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        _datePicker.SetBinding(DatePicker.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        _datePicker.SetBinding(DatePicker.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        _datePicker.SetBinding(DatePicker.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        _datePicker.SetBinding(DatePicker.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        _datePicker.SetBinding(CustomDatePicker.HorizontalTextAlignmentProperty, new Binding(nameof(HorizontalTextAlignment), source: this));
        _datePicker.SetBinding(DatePicker.AutomationIdProperty, new Binding(nameof(AutomationId), source: this));
        
        InputTapCommand = new Command(() => Focus());
        LeadingIconCommand = new Command(() => Focus());
        TrailingIcon = MaterialIcon.DatePicker;
        TrailingIconCommand = new Command(() => Focus());
        Content = _datePicker;
    }

    #endregion Constructor

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Text">Text</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(nameof(Text), typeof(string), typeof(MaterialDatePicker), defaultValue: null);

#nullable enable
    /// <summary>
    /// The backing store for the <see cref="Date">Date</see> bindable property.
    /// </summary>
    public static readonly BindableProperty DateProperty = BindableProperty.Create(nameof(Date), typeof(DateTime?), typeof(MaterialDatePicker), defaultValue: null, defaultBindingMode: BindingMode.TwoWay, propertyChanged:
        (bindable, oldValue, newValue) =>
        {
            var self = (MaterialDatePicker)bindable;
            self.OnDateChanged(oldValue as DateTime?, newValue as DateTime?);
        });
#nullable disable

    /// <summary>
    /// The backing store for the <see cref="MinimumDate">MinimumDate</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MinimumDateProperty = BindableProperty.Create(nameof(MinimumDate), typeof(DateTime), typeof(MaterialDatePicker), defaultValue: DateTime.MinValue, propertyChanging: OnDateRangeChanging, propertyChanged: OnDateRangeChanged);

    /// <summary>
    /// The backing store for the <see cref="MaximumDate">MaximumDate</see> bindable property.
    /// </summary>
    public static readonly BindableProperty MaximumDateProperty = BindableProperty.Create(nameof(MaximumDate), typeof(DateTime), typeof(MaterialDatePicker), defaultValue: DateTime.MaxValue, propertyChanging: OnDateRangeChanging, propertyChanged: OnDateRangeChanged);

    /// <summary>
    /// The backing store for the <see cref="Format">Format</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FormatProperty = BindableProperty.Create(nameof(Format), typeof(string), typeof(MaterialDatePicker), defaultValue: MaterialFormat.DateFormat);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialDatePicker), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialDatePicker), defaultValueCreator: DefaultCharacterSpacing);
    
    /// <summary>
    /// The backing store for the <see cref="DateSelectedCommand">DateSelectedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty DateSelectedCommandProperty = BindableProperty.Create(nameof(DateSelectedCommand), typeof(ICommand), typeof(MaterialDatePicker));

    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Internal implementation of the <see cref="DatePicker">DatePicker</see> control.
    /// </summary>
    /// <remarks>
    /// This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.
    /// </remarks>
    public DatePicker InternalDatePicker => _datePicker;

    /// <summary>
    /// Gets or sets the text displayed as the content of the input. It is set by the control from <see cref="Date">Date</see> and <see cref="Format">Format</see>, and cannot be changed by the user.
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
    /// Gets or sets the selected date.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// If the picker loses focus while no date is set, the date shown by the native picker is assigned.
    /// </remarks>
    public DateTime? Date
    {
        get => (DateTime?)GetValue(DateProperty);
        set => SetValue(DateProperty, value);
    }
#nullable disable

    /// <summary>
    /// Gets or sets the minimum selectable date.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="DateTime.MinValue">DateTime.MinValue</see>
    /// </default>
    public DateTime MinimumDate
    {
        get => (DateTime)GetValue(MinimumDateProperty);
        set => SetValue(MinimumDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the maximum selectable date.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="DateTime.MaxValue">DateTime.MaxValue</see>
    /// </default>
    public DateTime MaximumDate
    {
        get => (DateTime)GetValue(MaximumDateProperty);
        set => SetValue(MaximumDateProperty, value);
    }

    /// <summary>
    /// Gets or sets the format of the date displayed to the user.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFormat.DateFormat">MaterialFormat.DateFormat</see>: yyyy/MM/dd
    /// </default>
    /// <remarks>
    /// The format string is passed to <c>DateTime.ToString(string)</c>.
    /// </remarks>
    public string Format
    {
        get => (string)GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }
    
    /// <summary>
    /// Gets or sets whether the font of this date picker scales automatically according
    /// to the operating system settings.
    /// This is a bindable property.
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
    /// Gets or sets the number of device-independent units between characters of the text displayed by the date picker.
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
    /// Gets or sets the command to invoke when the selected date changes. This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null"/>
    /// </default>
    /// <remarks>
    /// The command is executed with a <see langword="null"/> parameter. It isn't executed when a new <see cref="MinimumDate">MinimumDate</see> or <see cref="MaximumDate">MaximumDate</see> moves the date into the range.
    /// </remarks>
    public ICommand DateSelectedCommand
    {
        get => (ICommand)GetValue(DateSelectedCommandProperty);
        set => SetValue(DateSelectedCommandProperty, value);
    }

    #endregion Properties

    #region Events

    /// <summary>
    /// Occurs when the selected date changes.
    /// </summary>
    /// <remarks>
    /// It isn't raised when a new <see cref="MinimumDate">MinimumDate</see> or <see cref="MaximumDate">MaximumDate</see> moves the date into the range.
    /// </remarks>
    public event EventHandler<DateSelectedEventArgs> DateSelected;
    
    #endregion Events

    #region Methods

    /// <inheritdoc />
    protected override void SetControlTemplate(MaterialInputType type)
    {
        if (_datePicker == null)
        {
            return;
        }

#if ANDROID
        var hOffset = 4;
        var vOffset = 2;
        switch (type)
        {
            case MaterialInputType.Filled:
                _datePicker.VerticalOptions = LayoutOptions.Center;
                _datePicker.Margin = new Thickness(hOffset, 0, 0, vOffset);
                break;
            case MaterialInputType.Outlined:
                _datePicker.VerticalOptions = LayoutOptions.Center;
                _datePicker.Margin = new Thickness(hOffset, 0, 0, 0);
                break;
        }
#endif
    }

    /// <inheritdoc />
    protected override void SetControlIsEnabled()
    {
        if (_datePicker != null)
            _datePicker.IsEnabled = IsEnabled;
    }

    /// <inheritdoc />
    protected override void OnControlAppearing()
    {
        if (_datePicker == null)
        {
            return;
        }
        
        // Setup events/animations
        _datePicker.Focused += ContentFocusChanged;
        _datePicker.Unfocused += ContentFocusChanged;
    }

    /// <inheritdoc />
    protected override void OnControlDisappearing()
    {
        if (_datePicker == null)
        {
            return;
        }
        
        // Cleanup events/animations
        _datePicker.Focused -= ContentFocusChanged;
        _datePicker.Unfocused -= ContentFocusChanged;
    }
    
    /// <inheritdoc />
    protected override void ContentFocusChanged(object sender, FocusEventArgs e)
    {
        base.ContentFocusChanged(sender, e);
        
        if (!IsFocused && _datePicker != null && !_datePicker.CustomDate.HasValue)
        {
            // Set the default date if the user doesn't select anything
            Date = _datePicker.InternalDateTime;
        }
    }
    
    // The inner picker clamps the date while MinimumDate or MaximumDate is being set: between the changing and changed
    // callbacks of those properties, the binding has already passed the new range to it.
    private static void OnDateRangeChanging(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is MaterialDatePicker self) self._isApplyingDateRange = true;
    }

    private static void OnDateRangeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is MaterialDatePicker self) self._isApplyingDateRange = false;
    }

    private void OnDateChanged(DateTime? oldValue, DateTime? newValue)
    {
        if (_datePicker == null)
        {
            return;
        }
        
        _datePicker.CustomDate = newValue;
        _datePicker.IsVisible = newValue is not null;
        Text =  newValue?.ToString(Format) ?? string.Empty;
        
        // A new MinimumDate or MaximumDate moves a date that falls outside the range into it. That isn't a date the user
        // selected. This used to be detected by comparing with MaximumDate, which also ignored a user picking that date.
        if (_isApplyingDateRange) return;
        if (DateSelectedCommand?.CanExecute(null) ?? false)
        {
            DateSelectedCommand?.Execute(null);
        }                               
        DateSelected?.Invoke(this, new DateSelectedEventArgs(oldValue, newValue));
    }

    /// <summary>
    /// Attempts to set focus to this element.
    /// </summary>
    /// <returns><see langword="true"/> if the focus was set to this element or the picker dialog was opened; <see langword="false"/> otherwise, for example when the picker is disabled.</returns>
    public new bool Focus()
    {
        if (_datePicker != null && IsEnabled)
        {
#if ANDROID
            var handler = _datePicker.Handler as IDatePickerHandler;
            handler?.PlatformView.PerformClick();
            return true;
#elif IOS || MACCATALYST
            return _datePicker.Focus();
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
        if (_datePicker != null)
        {
            _datePicker.Unfocus();
        }
    }

    #endregion Methods

    #region Styles
    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialDatePickerStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}
