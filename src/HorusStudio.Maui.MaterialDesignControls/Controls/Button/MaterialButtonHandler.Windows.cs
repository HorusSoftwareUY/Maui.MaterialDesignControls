using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialButtonHandler
{
    /// <summary>
    /// Applies the <see cref="MaterialButton.TextDecorations">TextDecorations</see> of the button to the native view.
    /// </summary>
    /// <param name="handler">The button handler.</param>
    /// <param name="button">The cross-platform button.</param>
    public static void MapTextDecorations(IButtonHandler handler, IButton button)
    {
        if (button is CustomButton customButton)
        {
            handler.PlatformView?.SetTextDecorations(customButton.TextDecorations);
        }
    }
}

