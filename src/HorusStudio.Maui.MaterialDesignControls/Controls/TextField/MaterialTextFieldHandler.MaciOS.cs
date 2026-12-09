using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialTextFieldHandler
{
    /// <summary>
    /// Removes the native background and border of the platform view.
    /// </summary>
    public static void MapBorder(IEntryHandler handler, IEntry entry)
    {
        handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
        handler.PlatformView.Layer.BorderWidth = 0;
        handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
    }

    /// <summary>
    /// Applies <c>CursorColor</c> to the platform view.
    /// </summary>
    public static void MapCursorColor(IEntryHandler handler, IEntry entry)
    {
        if (entry is CustomEntry customEntry && customEntry.CursorColor != null)
        {
            handler.PlatformView.TintColor = customEntry.CursorColor.ToPlatform();
        }
    }
}