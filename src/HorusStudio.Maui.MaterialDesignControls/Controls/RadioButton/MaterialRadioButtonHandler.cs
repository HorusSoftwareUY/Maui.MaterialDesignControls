using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler for the radio button used inside <see cref="MaterialRadioButton">MaterialRadioButton</see>. It applies the stroke color on each platform.
/// </summary>
public partial class MaterialRadioButtonHandler : RadioButtonHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialRadioButtonHandler">MaterialRadioButtonHandler</see>. It chains <see cref="RadioButtonHandler.Mapper">RadioButtonHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI radio buttons.
    /// </summary>
    public static new readonly PropertyMapper<IRadioButton, IRadioButtonHandler> Mapper = new(RadioButtonHandler.Mapper)
    {
        [nameof(CustomRadioButton.StrokeColor)] = MapStrokeColor,
#if IOS || MACCATALYST
        [nameof(CustomRadioButton.IsChecked)] = MapStrokeColor,
#endif
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialRadioButtonHandler">MaterialRadioButtonHandler</see> class.
    /// </summary>
    public MaterialRadioButtonHandler() : base(Mapper, CommandMapper)
    {
    }
}
