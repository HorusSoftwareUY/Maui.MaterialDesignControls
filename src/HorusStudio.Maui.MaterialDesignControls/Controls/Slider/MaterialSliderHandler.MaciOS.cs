using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;
using UIKit;
using CoreGraphics;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialSliderHandler : ISliderHandler
{
    /// <summary>
    /// Applies the Material design properties (track, thumb and user interaction) of the slider to the native view.
    /// </summary>
    /// <param name="handler">The slider handler.</param>
    /// <param name="slider">The cross-platform slider.</param>
    public static async void MapDesignProperties(ISliderHandler handler, ISlider slider)
    {
        if (slider is CustomSlider customSlider && handler.PlatformView is UISlider control)
        {
            control.UserInteractionEnabled = customSlider.UserInteractionEnabled;

            control.SetTrackDesign(customSlider.TrackHeight * 1.1f, customSlider.MinimumTrackColor.ToPlatform(), customSlider.MaximumTrackColor.ToPlatform(), customSlider.TrackCornerRadius);

            if (customSlider.ThumbImageSource is null)
            {
                nfloat padding = 5;
                nfloat thumbWidthWithPadding = customSlider.ThumbWidth + 2 * padding;
                nfloat thumbHeightWithPadding = (customSlider.ThumbHeight * 0.8f) + 2 * padding;

                UIColor backgroundColor = customSlider.ThumbBackgroundColor?.ToPlatform() ?? UIColor.Clear;
                var thumbImage = SliderImageRenderer.Render(new CGSize(thumbWidthWithPadding, thumbHeightWithPadding), thumbContext =>
                {
                    thumbContext.SetFillColor(backgroundColor.CGColor);
                    thumbContext.FillRect(new CGRect(0, 0, thumbWidthWithPadding, thumbHeightWithPadding));

                    thumbContext.SetFillColor(customSlider.ThumbColor.ToPlatform().CGColor);
                    UIBezierPath thumbPath = UIBezierPath.FromRoundedRect(new CGRect(padding, 3, customSlider.ThumbWidth, customSlider.ThumbHeight * 0.8f), customSlider.TrackCornerRadius);
                    if (thumbPath.CGPath is { } thumbCGPath)
                        thumbContext.AddPath(thumbCGPath);
                    thumbContext.FillPath();
                });

                control.SetThumbImage(thumbImage, UIControlState.Normal);
                control.SetThumbImage(thumbImage, UIControlState.Highlighted);
            }
            else
            {
                var image = await customSlider.ThumbImageSource.ToUIImageAsync();

                if(image is not null)
                {
                    CGSize thumbSize = new CGSize(customSlider.ThumbWidth, customSlider.ThumbHeight);

                    UIColor backgroundColor = customSlider.ThumbBackgroundColor?.ToPlatform() ?? UIColor.Clear;

                    var resizedImage = SliderImageRenderer.Render(thumbSize, context =>
                    {
                        context.SetFillColor(backgroundColor.CGColor);
                        context.FillRect(new CGRect(0, 0, thumbSize.Width, thumbSize.Height));

                        image.Draw(new CGRect(0, 1, thumbSize.Width, thumbSize.Height));
                    });

                    control.SetThumbImage(resizedImage, UIControlState.Normal);
                    control.SetThumbImage(resizedImage, UIControlState.Highlighted);
                }
            }
        }
    }
}

/// <summary>
/// Extension methods for <see cref="UISlider">UISlider</see>.
/// </summary>
public static class UISliderExtensions
{
    /// <summary>
    /// Draws the minimum and maximum track images of the slider with the given height, colors and corner radius.
    /// </summary>
    /// <param name="slider">The native slider.</param>
    /// <param name="height">The track height.</param>
    /// <param name="minimumTrackColor">The color of the active (minimum) track.</param>
    /// <param name="maximumTrackColor">The color of the inactive (maximum) track.</param>
    /// <param name="cornerRadius">The track corner radius.</param>
    public static void SetTrackDesign(this UISlider slider, double height, UIColor minimumTrackColor, UIColor maximumTrackColor, int cornerRadius)
    {
        var trackSize = new CGSize(slider.Bounds.Width, height * 0.9f);

        // Minimum track image
        var minTrackImage = SliderImageRenderer.Render(trackSize, _ =>
        {
            var minPath = UIBezierPath.FromRoundedRect(new CGRect(0, 0, slider.Bounds.Width, height * 0.7f), UIRectCorner.AllCorners, new CGSize(cornerRadius * 0.335f, cornerRadius * 0.335f));
            minimumTrackColor.SetFill();
            minPath.Fill();
        });

        // Maximum track image
        var maxTrackImage = SliderImageRenderer.Render(trackSize, _ =>
        {
            var maxPath = UIBezierPath.FromRoundedRect(new CGRect(0, 0, slider.Bounds.Width, height * 0.7f), UIRectCorner.AllCorners, new CGSize(cornerRadius * 0.335f, cornerRadius * 0.335f));
            maximumTrackColor.SetFill();
            maxPath.Fill();
        });

        // Apply the images to the slider
        slider.SetMinTrackImage(minTrackImage, UIControlState.Normal);
        slider.SetMaxTrackImage(maxTrackImage, UIControlState.Normal);
    }
}

/// <summary>
/// Draws the slider images with <see cref="UIGraphicsImageRenderer">UIGraphicsImageRenderer</see>. UIGraphics.BeginImageContextWithOptions, used
/// before, is not supported on iOS and Mac Catalyst 17 or later.
/// </summary>
static class SliderImageRenderer
{
    /// <summary>
    /// Draws an image of the given size, with the screen scale and a transparent background.
    /// </summary>
    /// <returns>The image, or null when the size is empty (for example, a slider not laid out yet), as the image
    /// context returned before.</returns>
    internal static UIImage? Render(CGSize size, Action<CGContext> draw)
    {
        if (size.Width <= 0 || size.Height <= 0) return null;

        using var renderer = new UIGraphicsImageRenderer(size);
        return renderer.CreateImage(rendererContext => draw(rendererContext.CGContext));
    }
}
