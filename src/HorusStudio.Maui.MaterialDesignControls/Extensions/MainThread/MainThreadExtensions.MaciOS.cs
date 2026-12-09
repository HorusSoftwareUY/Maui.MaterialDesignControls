using System.Runtime.CompilerServices;
using HorusStudio.Maui.MaterialDesignControls.Utils;

namespace UIKit;

static class MainThreadExtensions
{
    public static void SafeInvokeOnMainThread(this UIApplication app, Action action, [CallerFilePath] string? callerFilePath = null, [CallerMemberName] string? callerMemberName = null)
    {
        app.InvokeOnMainThread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, callerFilePath: callerFilePath, callerMemberName: callerMemberName);
            }
        });
    }
    
    public static Task SafeInvokeOnMainThreadAsync(this UIApplication app, Func<Task> func, [CallerFilePath] string? callerFilePath = null, [CallerMemberName] string? callerMemberName = null)
    {
        TaskCompletionSource result = new(TaskCreationOptions.RunContinuationsAsynchronously);
        
        app.InvokeOnMainThread(async () =>
        {
            try
            {
                await func();
                result.TrySetResult();
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, callerFilePath: callerFilePath, callerMemberName: callerMemberName);
                // Complete anyway so awaiting callers never hang; the error is already logged and reported through OnException.
                result.TrySetResult();
            }
        });
        
        return result.Task;
    }     
}