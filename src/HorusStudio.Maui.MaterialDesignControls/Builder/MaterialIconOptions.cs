namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default icons of <see cref="MaterialIcon"/>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialIconOptions
{
    /// <summary>
    /// Default error icon. Overrides <see cref="MaterialIcon.Error"/>.
    /// </summary>
    public ImageSource? Error { get; set; }
    /// <summary>
    /// Default date picker icon. Overrides <see cref="MaterialIcon.DatePicker"/>.
    /// </summary>
    public ImageSource? DatePicker { get; set; }
    /// <summary>
    /// Default picker icon. Overrides <see cref="MaterialIcon.Picker"/>.
    /// </summary>
    public ImageSource? Picker { get; set; }
    /// <summary>
    /// Default time picker icon. Overrides <see cref="MaterialIcon.TimePicker"/>.
    /// </summary>
    public ImageSource? TimePicker { get; set; }
}