using Android.App;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialTimePickerHandler
{
    /// <summary>
    /// Removes the native background, border tint and padding of the platform view.
    /// </summary>
    public static void MapBorder(ITimePickerHandler handler, ITimePicker timePicker)
    {
        handler.PlatformView.Background = null;
        handler.PlatformView.SetBackgroundColor(Android.Graphics.Color.Transparent);
        handler.PlatformView.BackgroundTintList = Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToPlatform());

        handler.PlatformView.SetPadding(0, 0, 0, 0);
    }

    /// <summary>
    /// Applies the horizontal text alignment of the inner control to the platform view.
    /// </summary>
    public static void MapHorizontalTextAlignment(ITimePickerHandler handler, ITimePicker timePicker)
    {
        if (timePicker is CustomTimePicker customPicker)
        {
            handler.PlatformView.Gravity = customPicker.HorizontalTextAlignment.ToGravityFlags();
        }
    }

    /// <summary>
    /// Gives or removes focus on the platform view to match <c>IsFocused</c> of the virtual view.
    /// </summary>
    public static void MapIsFocused(ITimePickerHandler handler, ITimePicker timePicker)
    {
        if (handler.PlatformView.IsFocused == timePicker.IsFocused) return;

        if (timePicker.IsFocused)
        {
            handler.PlatformView.RequestFocus();
        }
        else
        {
            handler.PlatformView.ClearFocus();
        }

    }

    private TimePickerDialog? _dialog;

    protected override TimePickerDialog CreateTimePickerDialog(int hour, int minute)
    {
        _dialog = base.CreateTimePickerDialog(hour, minute);
        _dialog.ShowEvent += OnDialogShown;
        _dialog.DismissEvent += OnDialogDismissed;
        return _dialog;
    }

    protected override void DisconnectHandler(MauiTimePicker platformView)
    {
        if (_dialog != null)
        {
            _dialog.ShowEvent -= OnDialogShown;
            _dialog.DismissEvent -= OnDialogDismissed;
        }
        base.DisconnectHandler(platformView);

        _dialog = null;
    }

    private void OnDialogShown(object? sender, EventArgs e)
    {
        this.VirtualView.IsFocused = true;
    }

    private void OnDialogDismissed(object? sender, EventArgs e)
    {
        this.VirtualView.IsFocused = false;
    }
}
