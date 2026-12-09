using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler used by <see cref="MaterialMultilineTextField">MaterialMultilineTextField</see> to render its inner editor without the native border.
/// </summary>
public partial class MaterialMultilineTextFieldHandler : EditorHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialMultilineTextFieldHandler">MaterialMultilineTextFieldHandler</see>. It chains <see cref="EditorHandler.Mapper">EditorHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI editors.
    /// </summary>
    public static new readonly PropertyMapper<IEditor, IEditorHandler> Mapper = new(EditorHandler.Mapper)
    {
        [nameof(CustomEditor)] = MapActiveIndicator,
        [nameof(CustomEditor.CursorColor)] = MapCursorColor
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialMultilineTextFieldHandler">MaterialMultilineTextFieldHandler</see> class.
    /// </summary>
    public MaterialMultilineTextFieldHandler() : base(Mapper, CommandMapper)
    {
    }
}
