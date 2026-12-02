using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialDatePickerHandler
{
    /// <summary>
    /// Removes the native border of the platform view.
    /// </summary>
    public static void MapBorder(IDatePickerHandler handler, IDatePicker picker)
    {
        handler.PlatformView.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
    }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public static void MapHorizontalTextAlignment(IDatePickerHandler handler, IDatePicker picker) { }

    /// <summary>
    /// Not supported on Windows: this method does nothing.
    /// </summary>
    public static void MapIsFocused(IDatePickerHandler handler, IDatePicker datePicker){ }
}
