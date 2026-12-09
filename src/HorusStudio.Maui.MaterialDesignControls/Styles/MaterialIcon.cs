namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// MaterialIcon defines the default icons used by the library.
/// </summary>
public static class MaterialIcon
{
    private const string DefaultErrorIcon = "mdc_ic_error.png";
    private const string DefaultDatePickerIcon = "mdc_ic_datepicker.png";
    private const string DefaultPickerIcon = "mdc_ic_picker.png";
    private const string DefaultTimePickerIcon = "mdc_ic_timepicker.png";

    private static ImageSource GetResource(string resourceName) => ImageSource.FromResource($"{typeof(MaterialIcon).Namespace}.Images.{resourceName}");

    /// <summary>
    /// Gets or sets the default trailing icon of <see cref="MaterialPicker">MaterialPicker</see>.
    /// </summary>
    /// <default><see href="https://fonts.google.com/icons?selected=Material+Icons+Outlined:expand_more"/></default>
    public static ImageSource Picker { get; set; } = GetResource(DefaultPickerIcon);

    /// <summary>
    /// Gets or sets the default icon shown by input controls when they have an error.
    /// </summary>
    /// <default><see href="https://fonts.google.com/icons?selected=Material+Icons+Outlined:error"/></default>
    public static ImageSource Error { get; set; } = GetResource(DefaultErrorIcon);

    /// <summary>
    /// Gets or sets the default trailing icon of <see cref="MaterialDatePicker">MaterialDatePicker</see>.
    /// </summary>
    /// <default><see href="https://fonts.google.com/icons?selected=Material+Icons+Outlined:calendar_today"/></default>
    public static ImageSource DatePicker { get; set; } = GetResource(DefaultDatePickerIcon);
    
    /// <summary>
    /// Gets or sets the default trailing icon of <see cref="MaterialTimePicker">MaterialTimePicker</see>.
    /// </summary>
    /// <default><see href="https://fonts.google.com/icons?selected=Material+Icons+Outlined:schedule"/></default>
    public static ImageSource TimePicker { get; set; } = GetResource(DefaultTimePickerIcon);

    internal static void Configure(MaterialIconOptions options)
    {
        if (options.DatePicker != null) DatePicker = options.DatePicker;
        if (options.Picker != null) Picker = options.Picker;
        if (options.TimePicker != null) TimePicker = options.TimePicker;
        if (options.Error != null) Error = options.Error;
    }
}