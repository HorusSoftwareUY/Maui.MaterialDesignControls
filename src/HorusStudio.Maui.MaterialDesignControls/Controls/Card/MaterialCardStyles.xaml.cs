namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Default style of <see cref="MaterialCard">MaterialCard</see>.
/// </summary>
/// <remarks>
/// <see cref="MaterialDesignControlsBuilderExtensions.UseMaterialDesignControls">UseMaterialDesignControls</see> adds it to the application resources when the app starts.
/// The setters of an implicit style you define for the control are added on top of it.
/// </remarks>
public partial class MaterialCardStyles : ResourceDictionary
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialCardStyles">MaterialCardStyles</see> class.
    /// </summary>
    public MaterialCardStyles()
    {
        InitializeComponent();
    }
}