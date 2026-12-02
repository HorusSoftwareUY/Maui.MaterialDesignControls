using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using UIKit;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialMultilineTextFieldHandler
{
    /// <summary>
    /// Removes the native background and border of the platform view.
    /// </summary>
    public static void MapActiveIndicator(IEditorHandler handler, IEditor editor)
    {
        handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
        handler.PlatformView.Layer.BorderWidth = 0;
    }

    /// <summary>
    /// Applies <c>CursorColor</c> to the platform view.
    /// </summary>
    public static void MapCursorColor(IEditorHandler handler, IEditor editor)
    {
        if (editor is CustomEditor customEditor && customEditor.CursorColor != null)
        {
            handler.PlatformView.TintColor = customEditor.CursorColor.ToPlatform();
        }
    }
}
