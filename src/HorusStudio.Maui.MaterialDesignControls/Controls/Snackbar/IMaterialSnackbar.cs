namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Abstraction to handle Snackbars that follow Material Design Guidelines. <see href="https://m3.material.io/components/snackbar/overview">See more</see>.
/// </summary>
/// <example>
/// <h3>C# sample</h3>
/// <code>
/// private readonly IMaterialSnackbar _snackbar;
/// 
/// public SnackbarViewModel(IMaterialSnackbar snackbar)
/// {
///     _snackbar = snackbar;
/// }
///
/// private void DefaultSnackbar()
/// {
///     _snackbar.Show(new MaterialSnackbarConfig("Default snackbar with custom action")
///     {
///         Action = new MaterialSnackbarConfig.ActionConfig("Close action", SnackbarAction)
///     });
/// }
/// </code>
/// 
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SnackbarPage.xaml)
/// </example>
/// <todoList>
/// * [macOS] Snackbars with icons are not shown due to an icon rendering issue.
/// * Add FontFamily, TextTransform and TextDecorations properties.
/// </todoList>
public interface IMaterialSnackbar
{
    /// <summary>
    /// Shows a message within a Snackbar component.
    /// </summary>
    /// <param name="message">Text to be displayed.</param>
    /// <param name="duration">Display time. Optional. Defaults to <see cref="MaterialSnackbarConfig.DefaultDuration">MaterialSnackbarConfig.DefaultDuration</see>. A value less than or equal to zero keeps the snackbar visible until it is dismissed.</param>
    /// <param name="action">Action button configuration. Optional. Tapping the button runs its action and dismisses the snackbar.</param>
    /// <param name="leadingIcon">Leading icon configuration. Optional.</param>
    /// <param name="trailingIcon">Trailing icon configuration. Optional.</param>
    /// <returns>A handle for the shown snackbar. Disposing it dismisses that snackbar, if it is still visible.</returns>
    IDisposable Show(string message, TimeSpan? duration = null, MaterialSnackbarConfig.ActionConfig? action = null, MaterialSnackbarConfig.IconConfig? leadingIcon = null, MaterialSnackbarConfig.IconConfig? trailingIcon = null);
    
    /// <summary>
    /// Shows a message within a Snackbar component from a custom configuration.
    /// </summary>
    /// <param name="config">Configuration object containing the information to be displayed on the snackbar.</param>
    /// <returns>A handle for the shown snackbar. Disposing it dismisses that snackbar, if it is still visible.</returns>
    IDisposable Show(MaterialSnackbarConfig config);
    
    /// <summary>
    /// Shows a message asynchronously within a Snackbar component.
    /// </summary>
    /// <param name="message">Text to be displayed.</param>
    /// <param name="duration">Display time. Optional. Defaults to <see cref="MaterialSnackbarConfig.DefaultDuration">MaterialSnackbarConfig.DefaultDuration</see>. A value less than or equal to zero keeps the snackbar visible until it is dismissed.</param>
    /// <param name="action">Action button configuration. Optional. Tapping the button runs its action and dismisses the snackbar.</param>
    /// <param name="leadingIcon">Leading icon configuration. Optional.</param>
    /// <param name="trailingIcon">Trailing icon configuration. Optional.</param>
    /// <param name="cancellationToken">Cancellation token. Optional. Cancelling it dismisses the snackbar.</param>
    /// <returns>A task that completes when the snackbar is dismissed.</returns>
    Task ShowAsync(string message, TimeSpan? duration = null, MaterialSnackbarConfig.ActionConfig? action = null, MaterialSnackbarConfig.IconConfig? leadingIcon = null, MaterialSnackbarConfig.IconConfig? trailingIcon = null, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Shows a message asynchronously within a Snackbar component from a custom configuration.
    /// </summary>
    /// <param name="config">Configuration object containing the information to be displayed on the snackbar.</param>
    /// <param name="cancellationToken">Cancellation token. Optional. Cancelling it dismisses the snackbar.</param>
    /// <returns>A task that completes when the snackbar is dismissed.</returns>
    Task ShowAsync(MaterialSnackbarConfig config, CancellationToken cancellationToken = default);
}