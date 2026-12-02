using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialRadioButtonHandler
{
    /// <summary>
    /// Applies the radio button's stroke color to the native Android radio button.
    /// </summary>
    /// <param name="handler">The handler of the radio button.</param>
    /// <param name="radioButton">The radio button whose stroke color is applied.</param>
    public new static void MapStrokeColor(IRadioButtonHandler handler, IRadioButton radioButton)
    {
        if (radioButton is CustomRadioButton customRadioButton && customRadioButton.StrokeColor != null && handler.PlatformView != null && handler.PlatformView is Android.Widget.RadioButton androidRadioButton)
        {
            var strokeColor = customRadioButton.StrokeColor.ToPlatform();
            androidRadioButton.ButtonTintList = Android.Content.Res.ColorStateList.ValueOf(strokeColor);
        }
    }
}
