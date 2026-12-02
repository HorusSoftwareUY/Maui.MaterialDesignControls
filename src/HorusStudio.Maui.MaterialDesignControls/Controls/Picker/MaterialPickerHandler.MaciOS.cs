using Microsoft.Maui.Handlers;
using UIKit;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialPickerHandler
{
    /// <summary>
    /// Removes the native background and border of the platform view.
    /// </summary>
    public static void MapBorder(IPickerHandler handler, IPicker picker)
    {
        handler.PlatformView.BackgroundColor = UIKit.UIColor.Clear;
        handler.PlatformView.Layer.BorderWidth = 0;
        handler.PlatformView.BorderStyle = UIKit.UITextBorderStyle.None;
    }

    /// <summary>
    /// Applies the horizontal text alignment of the inner control to the platform view.
    /// </summary>
    public new static void MapHorizontalTextAlignment(IPickerHandler handler, IPicker picker)
    {
        if (picker is CustomPicker customPicker
            && handler != null
            && handler.PlatformView != null)
        {
            handler.PlatformView.TextAlignment = customPicker.HorizontalTextAlignment.ToUIKit();
        }
    }
    
    /// <summary>
    /// Clears the text displayed by the native picker.
    /// </summary>
    public void ClearText()
    {
        MainThreadExtensions.SafeRunOnUiThread(() => 
        { 
            if (VirtualView.Handler is PickerHandler handler 
                && handler.PlatformView is UITextField textField)
            {
                textField.Text = string.Empty;
            }
        });
    }
}
