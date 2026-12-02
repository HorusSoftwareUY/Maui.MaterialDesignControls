using System.Globalization;

namespace HorusStudio.Maui.MaterialDesignControls.Converters;

/// <summary>
/// Determines the trailing icon source based on three values:
/// the default trailing icon source, the has-error flag and the error trailing icon source.
/// Usage:
/// 0: TrailingIcon
/// 1: HasError
/// 2: ErrorIcon
/// </summary>
class TrailingIconSourceConverter : IMultiValueConverter
{
    public object? Convert(object?[]? values, Type targetType, object? parameter, CultureInfo culture)
    {
        // The target is an ImageSource: no icon is null. It used to return false, which isn't an ImageSource.
        if (values is null || values.Length < 3) return null;
        
        var trailingIcon = values[0] as ImageSource;
        var hasError = values[1] is true;
        var errorIcon = values[2] as ImageSource;

        return hasError ? errorIcon ?? trailingIcon : trailingIcon;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
