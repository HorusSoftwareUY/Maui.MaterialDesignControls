using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler used by <see cref="MaterialTextField">MaterialTextField</see> to render its inner entry without the native border.
/// </summary>
public partial class MaterialTextFieldHandler : EntryHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialTextFieldHandler">MaterialTextFieldHandler</see>. It chains <see cref="EntryHandler.Mapper">EntryHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI entries.
    /// </summary>
    public static new readonly PropertyMapper<IEntry, IEntryHandler> Mapper = new(EntryHandler.Mapper)
    {
        [nameof(CustomEntry)] = MapBorder,
        [nameof(CustomEntry.CursorColor)] = MapCursorColor
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialTextFieldHandler">MaterialTextFieldHandler</see> class.
    /// </summary>
    public MaterialTextFieldHandler() : base(Mapper, CommandMapper)
    {
    }
}