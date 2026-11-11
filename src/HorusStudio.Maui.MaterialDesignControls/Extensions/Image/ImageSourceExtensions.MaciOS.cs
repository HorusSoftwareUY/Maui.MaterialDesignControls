using UIKit;

namespace Microsoft.Maui.Controls;
static partial class ImageSourceExtensions
{
    // MAUI 11 no longer ships Microsoft.Maui.Controls.Compatibility, so the
    // Compatibility image handlers are gone; use MAUI's image source services.
    public static async Task<UIImage?> ToUIImageAsync(this ImageSource source, IMauiContext mauiContext)
    {
        if (source is null) return null;

        var result = await source.GetPlatformImageAsync(mauiContext);
        return result?.Value;
    }
}
