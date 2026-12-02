namespace UIKit;

using CoreGraphics;

static class ImageExtensions
{
    /// <summary>
    /// Loads an image by file name from the app bundle, or from a path.
    /// </summary>
    /// <remarks>
    /// <c>new UIImage(name)</c> opens the name as a path relative to the working directory: that only works on iOS,
    /// where it is the bundle root. On Mac Catalyst the resources live in Contents/Resources, the file wasn't found
    /// and the constructor threw, leaving the FAB and snackbar icons half built.
    /// </remarks>
    public static UIImage? FromSource(string? source)
    {
        if (string.IsNullOrEmpty(source)) return null;

        return UIImage.FromBundle(source) ?? UIImage.FromFile(source);
    }

    public static UIImage ScaleTo(this UIImage image, double newSize)
    {
        double width = image.Size.Width;
        double height = image.Size.Height;
        
        CGSize size;
        var ratio = width / height;
        if (width < height)
        {
            size = new CGSize(newSize * ratio, newSize);
        }
        else size = new CGSize(newSize, newSize / ratio);

        var renderer = new UIGraphicsImageRenderer(size);
        var resizedImage = renderer.CreateImage((UIGraphicsImageRendererContext context) =>
        {
            image.Draw(new CGRect(CGPoint.Empty, size));
        }).ImageWithRenderingMode(UIImageRenderingMode.AlwaysOriginal);

        return resizedImage;
    }
}