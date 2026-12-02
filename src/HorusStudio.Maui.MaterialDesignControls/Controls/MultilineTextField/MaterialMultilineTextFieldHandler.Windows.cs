using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialMultilineTextFieldHandler
{
    /// <summary>
    /// Removes the native border of the platform view.
    /// </summary>
    public static void MapActiveIndicator(IEditorHandler handler, IEditor editor)
    {
        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
    }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public static void MapCursorColor(IEditorHandler handler, IEditor editor){ }
}
