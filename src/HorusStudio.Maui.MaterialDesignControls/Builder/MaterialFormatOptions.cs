namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default string formats of <see cref="MaterialFormat"/>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialFormatOptions
{
    /// <summary>
    /// Default date format. Overrides <see cref="MaterialFormat.DateFormat"/>.
    /// </summary>
    public string? DateFormat { get; set; }
    /// <summary>
    /// Default time format. Overrides <see cref="MaterialFormat.TimeFormat"/>.
    /// </summary>
    public string? TimeFormat { get; set; }
}