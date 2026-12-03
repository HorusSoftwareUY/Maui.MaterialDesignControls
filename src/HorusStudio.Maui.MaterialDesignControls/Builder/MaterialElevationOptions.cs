namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default shadows of <see cref="MaterialElevation">MaterialElevation</see>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialElevationOptions
{
    /// <summary>
    /// Shadow of elevation level 1. Overrides <see cref="MaterialElevation.Level1">MaterialElevation.Level1</see>.
    /// </summary>
    public Shadow? Level1 { get; set; }
    /// <summary>
    /// Shadow of elevation level 2. Overrides <see cref="MaterialElevation.Level2">MaterialElevation.Level2</see>.
    /// </summary>
    public Shadow? Level2 { get; set; }
    /// <summary>
    /// Shadow of elevation level 3. Overrides <see cref="MaterialElevation.Level3">MaterialElevation.Level3</see>.
    /// </summary>
    public Shadow? Level3 { get; set; }
    /// <summary>
    /// Shadow of elevation level 4. Overrides <see cref="MaterialElevation.Level4">MaterialElevation.Level4</see>.
    /// </summary>
    public Shadow? Level4 { get; set; }
    /// <summary>
    /// Shadow of elevation level 5. Overrides <see cref="MaterialElevation.Level5">MaterialElevation.Level5</see>.
    /// </summary>
    public Shadow? Level5 { get; set; }
}

