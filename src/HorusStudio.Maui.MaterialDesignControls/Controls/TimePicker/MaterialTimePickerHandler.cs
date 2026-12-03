using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler used by <see cref="MaterialTimePicker">MaterialTimePicker</see> to render its inner time picker without the native border.
/// </summary>
public partial class MaterialTimePickerHandler : TimePickerHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialTimePickerHandler">MaterialTimePickerHandler</see>. It chains <see cref="TimePickerHandler.Mapper">TimePickerHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI time pickers.
    /// </summary>
    public static new readonly PropertyMapper<ITimePicker, ITimePickerHandler> Mapper = new(TimePickerHandler.Mapper)
    {
        [nameof(CustomTimePicker)] = MapBorder,
        [nameof(CustomTimePicker.HorizontalTextAlignment)] = MapHorizontalTextAlignment,
        [nameof(CustomTimePicker.IsFocused)] = MapIsFocused
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialTimePickerHandler">MaterialTimePickerHandler</see> class.
    /// </summary>
    public MaterialTimePickerHandler() : base(Mapper, CommandMapper)
    {
    }
}
