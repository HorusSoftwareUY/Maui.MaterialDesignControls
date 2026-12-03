namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// MaterialFormat defines the default string formats used by the library.
/// </summary>
public static class MaterialFormat
{
    /// <summary>
    /// Built-in date format: "yyyy/MM/dd". It is the initial value of <see cref="DateFormat">DateFormat</see>.
    /// </summary>
    public const string DefaultDateFormat = "yyyy/MM/dd";

    /// <summary>
    /// Built-in time format: "t", the current culture's short time pattern (e.g. "2:30 PM"). It is the initial value of <see cref="TimeFormat">TimeFormat</see>.
    /// </summary>
    public const string DefaultTimeFormat = "t";

    /// <summary>
    /// Gets or sets the date format used by default by <see cref="MaterialDatePicker">MaterialDatePicker</see>.
    /// </summary>
    /// <default>yyyy/MM/dd</default>
    public static string DateFormat { get; set; } = DefaultDateFormat;

    /// <summary>
    /// Gets or sets the time format used by default by <see cref="MaterialTimePicker">MaterialTimePicker</see>, which applies it as a <see cref="DateTime">DateTime</see> format.
    /// </summary>
    /// <default>t (the current culture's short time pattern, e.g. "2:30 PM")</default>
    public static string TimeFormat { get; set; } = DefaultTimeFormat;

    internal static void Configure(MaterialFormatOptions options)
    {
        if (options.DateFormat != null) DateFormat = options.DateFormat;
        if (options.TimeFormat != null) TimeFormat = options.TimeFormat;
    }
}