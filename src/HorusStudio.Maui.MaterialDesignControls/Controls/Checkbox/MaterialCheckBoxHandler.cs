using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler for the check box used inside <see cref="MaterialCheckBox">MaterialCheckBox</see>. On iOS and Mac Catalyst it draws the box and tick colors.
/// </summary>
public partial class MaterialCheckBoxHandler : CheckBoxHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialCheckBoxHandler">MaterialCheckBoxHandler</see>. It chains <see cref="CheckBoxHandler.Mapper">CheckBoxHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI check boxes.
    /// </summary>
    public static new readonly PropertyMapper<ICheckBox, ICheckBoxHandler> Mapper = new(CheckBoxHandler.Mapper)
    {
        [nameof(CheckBox.Color)] = MapForeground,
#if IOS || MACCATALYST
        [nameof(CustomCheckBox.TickColor)] = MapForeground,
#endif
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialCheckBoxHandler">MaterialCheckBoxHandler</see> class.
    /// </summary>
    public MaterialCheckBoxHandler() : base(Mapper, CommandMapper)
    {
    }
}
