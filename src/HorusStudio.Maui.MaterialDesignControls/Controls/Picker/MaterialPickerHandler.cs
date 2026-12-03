using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler used by <see cref="MaterialPicker">MaterialPicker</see> to render its inner picker without the native border.
/// </summary>
public partial class MaterialPickerHandler : PickerHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialPickerHandler">MaterialPickerHandler</see>. It chains <see cref="PickerHandler.Mapper">PickerHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI pickers.
    /// </summary>
    public static new readonly PropertyMapper<IPicker, IPickerHandler> Mapper = new(PickerHandler.Mapper)
    {
        [nameof(CustomPicker)] = MapBorder,
        [nameof(CustomPicker.HorizontalTextAlignment)] = MapHorizontalTextAlignment
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialPickerHandler">MaterialPickerHandler</see> class.
    /// </summary>
    public MaterialPickerHandler() : base(Mapper, CommandMapper)
    {
    }
}
