namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default shadows of <see cref="MaterialElevation"/>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialElevationOptions
{
    /// <summary>
    /// Shadow of elevation level 1. Overrides <see cref="MaterialElevation.Level1"/>.
    /// </summary>
    public Shadow? Level1 { get; set; }
    /// <summary>
    /// Shadow of elevation level 2. Overrides <see cref="MaterialElevation.Level2"/>.
    /// </summary>
    public Shadow? Level2 { get; set; }
    /// <summary>
    /// Shadow of elevation level 3. Overrides <see cref="MaterialElevation.Level3"/>.
    /// </summary>
    public Shadow? Level3 { get; set; }
    /// <summary>
    /// Shadow of elevation level 4. Overrides <see cref="MaterialElevation.Level4"/>.
    /// </summary>
    public Shadow? Level4 { get; set; }
    /// <summary>
    /// Shadow of elevation level 5. Overrides <see cref="MaterialElevation.Level5"/>.
    /// </summary>
    public Shadow? Level5 { get; set; }
}

