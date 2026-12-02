using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialTimePickerHandler
{
    /// <summary>
    /// Removes the native border of the platform view.
    /// </summary>
    public static void MapBorder(ITimePickerHandler handler, ITimePicker timePicker)
    {
        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
    }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public static void MapHorizontalTextAlignment(ITimePickerHandler handler, ITimePicker timePicker) { }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public static void MapIsFocused(ITimePickerHandler handler, ITimePicker timePicker) { }
}
