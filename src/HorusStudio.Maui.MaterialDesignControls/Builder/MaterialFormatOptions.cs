namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default string formats of <see cref="MaterialFormat">MaterialFormat</see>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialFormatOptions
{
    /// <summary>
    /// Default date format. Overrides <see cref="MaterialFormat.DateFormat">MaterialFormat.DateFormat</see>.
    /// </summary>
    public string? DateFormat { get; set; }
    /// <summary>
    /// Default time format. Overrides <see cref="MaterialFormat.TimeFormat">MaterialFormat.TimeFormat</see>.
    /// </summary>
    public string? TimeFormat { get; set; }
}