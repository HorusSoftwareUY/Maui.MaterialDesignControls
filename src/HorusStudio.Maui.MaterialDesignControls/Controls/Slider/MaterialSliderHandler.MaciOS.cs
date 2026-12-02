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

                UIGraphics.BeginImageContextWithOptions(new CGSize(thumbWidthWithPadding, thumbHeightWithPadding), false, 0.0f);
                var thumbContext = UIGraphics.GetCurrentContext();

                UIColor backgroundColor = customSlider.ThumbBackgroundColor?.ToPlatform() ?? UIColor.Clear;
                thumbContext.SetFillColor(backgroundColor.CGColor);
                thumbContext.FillRect(new CGRect(0, 0, thumbWidthWithPadding, thumbHeightWithPadding));

                thumbContext.SetFillColor(customSlider.ThumbColor.ToPlatform().CGColor);
                UIBezierPath thumbPath = UIBezierPath.FromRoundedRect(new CGRect(padding, 3, customSlider.ThumbWidth, customSlider.ThumbHeight * 0.8f), customSlider.TrackCornerRadius);
                thumbContext.AddPath(thumbPath.CGPath);
                thumbContext.FillPath();

                var thumbImage = UIGraphics.GetImageFromCurrentImageContext();
                UIGraphics.EndImageContext();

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

                    UIGraphics.BeginImageContextWithOptions(thumbSize, false, 0.0f);

                    using var context = UIGraphics.GetCurrentContext();
                    context.SetFillColor(backgroundColor.CGColor);
                    context.FillRect(new CGRect(0, 0, thumbSize.Width, thumbSize.Height));

                    image.Draw(new CGRect(0, 1, thumbSize.Width, thumbSize.Height));
                    UIImage resizedImage = UIGraphics.GetImageFromCurrentImageContext();
                    UIGraphics.EndImageContext();

                    control.SetThumbImage(resizedImage, UIControlState.Normal);
                    control.SetThumbImage(resizedImage, UIControlState.Highlighted);
                }
            }
        }
    }
}

/// <summary>
/// Extension methods for <see cref="UISlider"/>.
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
        // Minimum track image
        UIGraphics.BeginImageContextWithOptions(new CGSize(slider.Bounds.Width, height * 0.9f), false, 0);
        var minPath = UIBezierPath.FromRoundedRect(new CGRect(0, 0, slider.Bounds.Width, height * 0.7f), UIRectCorner.AllCorners, new CGSize(cornerRadius * 0.335f, cornerRadius * 0.335f));
        minimumTrackColor.SetFill();
        minPath.Fill();
        UIImage minTrackImage = UIGraphics.GetImageFromCurrentImageContext();
        UIGraphics.EndImageContext();

        // Maximum track image
        UIGraphics.BeginImageContextWithOptions(new CGSize(slider.Bounds.Width, height * 0.9f), false, 0);
        var maxPath = UIBezierPath.FromRoundedRect(new CGRect(0, 0, slider.Bounds.Width, height * 0.7f), UIRectCorner.AllCorners, new CGSize(cornerRadius * 0.335f, cornerRadius * 0.335f));
        maximumTrackColor.SetFill();
        maxPath.Fill();
        UIImage maxTrackImage = UIGraphics.GetImageFromCurrentImageContext();
        UIGraphics.EndImageContext();

        // Apply the images to the slider
        slider.SetMinTrackImage(minTrackImage, UIControlState.Normal);
        slider.SetMaxTrackImage(maxTrackImage, UIControlState.Normal);
    }
}


