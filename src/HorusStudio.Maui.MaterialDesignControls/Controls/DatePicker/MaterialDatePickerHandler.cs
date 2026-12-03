using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler used by <see cref="MaterialDatePicker">MaterialDatePicker</see> to render its inner date picker without the native border.
/// </summary>
public partial class MaterialDatePickerHandler : DatePickerHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialDatePickerHandler">MaterialDatePickerHandler</see>. It chains <see cref="DatePickerHandler.Mapper">DatePickerHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI date pickers.
    /// </summary>
    public static new readonly PropertyMapper<IDatePicker, IDatePickerHandler> Mapper = new(DatePickerHandler.Mapper)
    {
        [nameof(CustomDatePicker)] = MapBorder,
        [nameof(CustomDatePicker.HorizontalTextAlignment)] = MapHorizontalTextAlignment,
        [nameof(CustomDatePicker.IsFocused)] = MapIsFocused
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialDatePickerHandler">MaterialDatePickerHandler</see> class.
    /// </summary>
    public MaterialDatePickerHandler() : base(Mapper, CommandMapper)
    {
    }
}
