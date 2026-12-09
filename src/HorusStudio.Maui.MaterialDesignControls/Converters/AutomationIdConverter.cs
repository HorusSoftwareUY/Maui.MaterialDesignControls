using System.Globalization;

namespace HorusStudio.Maui.MaterialDesignControls.Converters;

/// <summary>
/// Builds an AutomationId for an inner element by appending the converter parameter to the bound value.
/// </summary>
public class AutomationIdConverter : IValueConverter
{
    /// <summary>
    /// Returns "{value}_{parameter}", or just the value when the parameter is empty.
    /// </summary>
    /// <param name="value">Base AutomationId.</param>
    /// <param name="targetType">Type of the binding target property.</param>
    /// <param name="parameter">Suffix to append.</param>
    /// <param name="culture">Culture to use in the converter.</param>
    /// <returns>The resulting AutomationId, or <see langword="null"/> when the value is null or empty.</returns>
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is string valueString && !string.IsNullOrEmpty(valueString))
        {
            if (parameter is string parameterString && !string.IsNullOrEmpty(parameterString))
            {
                return $"{valueString}_{parameterString}";
            }
            else
            {
                return valueString;
            }
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Not supported.
    /// </summary>
    /// <exception cref="NotImplementedException">Always thrown.</exception>
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}