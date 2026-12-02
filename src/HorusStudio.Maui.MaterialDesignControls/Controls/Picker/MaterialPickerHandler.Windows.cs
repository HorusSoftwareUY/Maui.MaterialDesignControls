using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialPickerHandler
{
    /// <summary>
    /// Removes the native border of the platform view.
    /// </summary>
    public static void MapBorder(IPickerHandler handler, IPicker picker)
    {
        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
    }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public new static void MapHorizontalTextAlignment(IPickerHandler handler, IPicker picker)
    {
    }
}
