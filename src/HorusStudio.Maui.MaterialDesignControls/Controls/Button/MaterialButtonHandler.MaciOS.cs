using System.ComponentModel;
using CoreGraphics;
using Microsoft.Maui.Handlers;
using UIKit;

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

    /// <inheritdoc />
    protected override void ConnectHandler(UIButton platformView)
    {
        base.ConnectHandler(platformView);

        if (VirtualView is Button button)
        {
            button.PropertyChanged += OnElementPropertyChanged;
        }
    }

    /// <inheritdoc />
    protected override void DisconnectHandler(UIButton platformView)
    {
        base.DisconnectHandler(platformView);

        if (VirtualView is Button button)
        {
            button.PropertyChanged -= OnElementPropertyChanged;
        }
    }

    private void OnElementPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        // The image source loads asynchronously and no property changes when it lands, so the size is
        // checked on every property change. SetIconSize returns early once the icon is already resized.
        if (VirtualView is CustomButton customButton)
        {
            SetIconSize(PlatformView, customButton);
        }
    }

    private void SetIconSize(UIButton button, CustomButton customButton)
    {
        if (button.ImageView.Image is null || button.CurrentImage is null || customButton.IconSize == Size.Zero)
        {
            return;
        }

        var newSize = new CGSize(customButton.IconSize.Width, customButton.IconSize.Height);
        var renderingMode = customButton.ApplyIconTintColor ? UIImageRenderingMode.AlwaysTemplate : UIImageRenderingMode.AlwaysOriginal;
        if (button.CurrentImage.Size == newSize && button.CurrentImage.RenderingMode == renderingMode)
        {
            // Already resized: re-rendering it on every property change was costly and degraded the image.
            return;
        }

        var resizedImage = ResizeImage(button.CurrentImage, newSize, customButton.ApplyIconTintColor);
        button.SetImage(resizedImage, UIControlState.Normal);
    }

    private UIImage ResizeImage(UIImage icon, CGSize newSize, bool applyIconTintColor)
    {
        var renderer = new UIGraphicsImageRenderer(newSize);
        var resizedImage = renderer.CreateImage(context =>
        {
            icon.Draw(new CGRect(0, 0, newSize.Width, newSize.Height));
        });

        if (applyIconTintColor)
        {
            return resizedImage.ImageWithRenderingMode(UIImageRenderingMode.AlwaysTemplate);
        }
        else
        {
            return resizedImage.ImageWithRenderingMode(UIImageRenderingMode.AlwaysOriginal);
        }
    }
}