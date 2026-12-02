namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Options to override the default animations of <see cref="MaterialAnimation"/>. Properties left null keep their default value.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialAnimationOptions
{
    /// <summary>
    /// Not used by the library.
    /// </summary>
    public double? Parameter { get; set; }
    /// <summary>
    /// Default touch animation. Overrides <see cref="MaterialAnimation.TouchAnimationType"/>.
    /// </summary>
    public TouchAnimationTypes? TouchAnimationType { get; set; }
    /// <summary>
    /// Default error animation. Overrides <see cref="MaterialAnimation.ErrorAnimationType"/>.
    /// </summary>
    public ErrorAnimationTypes? ErrorAnimationType { get; set; }
}