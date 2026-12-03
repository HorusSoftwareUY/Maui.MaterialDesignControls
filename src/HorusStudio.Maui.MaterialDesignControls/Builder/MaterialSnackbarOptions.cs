namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default configuration of <see cref="IMaterialSnackbar">IMaterialSnackbar</see>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialSnackbarOptions
{
    /// <summary>
    /// Default margin of the snackbar.
    /// </summary>
    public Thickness? DefaultMargin { get; set; }
    /// <summary>
    /// Default padding of the snackbar.
    /// </summary>
    public Thickness? DefaultPadding { get; set; }
    /// <summary>
    /// Default position of the snackbar.
    /// </summary>
    public MaterialSnackbarPosition? DefaultPosition { get; set; }
    /// <summary>
    /// Default icon size of the snackbar.
    /// </summary>
    public int? DefaultIconSize { get; set; }
    /// <summary>
    /// Default corner radius of the snackbar.
    /// </summary>
    public float? DefaultCornerRadius { get; set; }
    /// <summary>
    /// Default background color of the snackbar.
    /// </summary>
    public Color? DefaultBackgroundColor { get; set; }
    /// <summary>
    /// Default text color of the snackbar.
    /// </summary>
    public Color? DefaultTextColor { get; set; }
    /// <summary>
    /// Default font size of the snackbar.
    /// </summary>
    public double? DefaultFontSize { get; set; }
    /// <summary>
    /// Default character spacing of the snackbar.
    /// </summary>
    public double? DefaultCharacterSpacing { get; set; }
    /// <summary>
    /// Default line break mode of the snackbar.
    /// </summary>
    public LineBreakMode? DefaultLineBreakMode { get; set; }
    /// <summary>
    /// Default font attributes of the snackbar.
    /// </summary>
    public FontAttributes? DefaultFontAttributes { get; set; }
    /// <summary>
    /// Default action color of the snackbar.
    /// </summary>
    public Color? DefaultActionColor { get; set; }
    /// <summary>
    /// Default action size of the snackbar.
    /// </summary>
    public double? DefaultActionSize { get; set; }
    /// <summary>
    /// Default action text decorations of the snackbar.
    /// </summary>
    public TextDecorations? DefaultActionTextDecorations { get; set; }
    /// <summary>
    /// Default icon color of the snackbar.
    /// </summary>
    public Color? DefaultIconColor { get; set; }
    /// <summary>
    /// Default duration of the snackbar.
    /// </summary>
    public TimeSpan? DefaultDuration { get; set; }
    /// <summary>
    /// Default spacing of the snackbar.
    /// </summary>
    public int? DefaultSpacing { get; set; }
}