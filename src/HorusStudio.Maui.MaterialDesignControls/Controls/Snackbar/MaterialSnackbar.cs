#if ANDROID
using Platform = Microsoft.Maui.ApplicationModel.Platform;
using Android.App;
#elif IOS || MACCATALYST
using UIKit;
#endif

namespace HorusStudio.Maui.MaterialDesignControls;

class MaterialSnackbar : IMaterialSnackbar
{
    // The service is a singleton: each Show returns its own handle, so disposing it dismisses that snackbar only.
    // It used to return the service itself, which disposed the current snackbar once and then did nothing.

    public IDisposable Show(MaterialSnackbarConfig config)
    {
        var handle = new SnackbarHandle();
#if ANDROID
        var activity = Platform.CurrentActivity!;
        activity.SafeRunOnUiThread(() =>
        {
            var snackbar = new MaterialSnackbarBuilder(activity, config);
            if (handle.Attach(snackbar)) snackbar.Show();
            else snackbar.Dismiss();
        });
#elif IOS || MACCATALYST
        var app = UIApplication.SharedApplication;
        app.SafeInvokeOnMainThread(() =>
        {
            var snackbar = new MaterialSnackbarBuilder(config);
            if (handle.Attach(snackbar)) snackbar.Show();
            else snackbar.Dismiss();
        });
#endif
        return handle;
    }

    public IDisposable Show(string message,
        TimeSpan? duration = null,
        MaterialSnackbarConfig.ActionConfig? action = null,
        MaterialSnackbarConfig.IconConfig? leadingIcon = null,
        MaterialSnackbarConfig.IconConfig? trailingIcon = null)
        => Show(new MaterialSnackbarConfig(message)
        {
            LeadingIcon = leadingIcon,
            TrailingIcon = trailingIcon,
            Duration = duration ?? MaterialSnackbarConfig.DefaultDuration,
            Action = action
        });

    public Task ShowAsync(string message,
        TimeSpan? duration = null,
        MaterialSnackbarConfig.ActionConfig? action = null,
        MaterialSnackbarConfig.IconConfig? leadingIcon = null,
        MaterialSnackbarConfig.IconConfig? trailingIcon = null,
        CancellationToken cancellationToken = default)
        => ShowAsync(new MaterialSnackbarConfig(message)
        {
            LeadingIcon = leadingIcon,
            TrailingIcon = trailingIcon,
            Duration = duration ?? MaterialSnackbarConfig.DefaultDuration,
            Action = action
        }, cancellationToken);

    public async Task ShowAsync(MaterialSnackbarConfig config, CancellationToken cancellationToken = default)
    {
        // Cancelling dismisses this snackbar, not whichever one the service showed last.
        using var handle = new SnackbarHandle();
        await using (cancellationToken.Register(handle.Dispose))
        {
#if ANDROID
            var activity = Platform.CurrentActivity!;
            await activity.SafeRunOnUiThreadAsync(() =>
            {
                var snackbar = new MaterialSnackbarBuilder(activity, config);
                if (handle.Attach(snackbar)) return snackbar.ShowAsync();

                snackbar.Dismiss();
                return Task.CompletedTask;
            });
#elif IOS || MACCATALYST
            var app = UIApplication.SharedApplication;
            await app.SafeInvokeOnMainThreadAsync(() =>
            {
                var snackbar = new MaterialSnackbarBuilder(config);
                if (handle.Attach(snackbar)) return snackbar.ShowAsync();

                snackbar.Dismiss();
                return Task.CompletedTask;
            });
#endif
        }
    }

    private sealed class SnackbarHandle : IDisposable
    {
        private readonly object _lock = new();
        private MaterialSnackbarBuilder? _snackbar;
        private bool _isDisposed;

        /// <summary>
        /// Links the snackbar built on the UI thread to this handle.
        /// </summary>
        /// <returns>False when the handle was disposed before the snackbar was built: it must be dismissed instead of shown.</returns>
        public bool Attach(MaterialSnackbarBuilder snackbar)
        {
            lock (_lock)
            {
                if (_isDisposed) return false;
                _snackbar = snackbar;
            }
            return true;
        }

        public void Dispose()
        {
            MaterialSnackbarBuilder? snackbar;
            lock (_lock)
            {
                if (_isDisposed) return;
                _isDisposed = true;
                snackbar = _snackbar;
                _snackbar = null;
            }

            // Dismissing an already dismissed snackbar (timer, action or cancellation) does nothing.
            if (snackbar is not null)
            {
                MainThreadExtensions.SafeRunOnUiThread(snackbar.Dismiss);
            }
        }
    }
}
