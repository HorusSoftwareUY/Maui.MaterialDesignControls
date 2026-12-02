using Android.Graphics.Drawables;
using Android.OS;
using Microsoft.Maui.Handlers;
using Microsoft.Maui.Platform;

namespace HorusStudio.Maui.MaterialDesignControls;

public partial class MaterialMultilineTextFieldHandler
{
    /// <summary>
    /// Removes the native active indicator (underline) and background of the platform view.
    /// </summary>
    public static void MapActiveIndicator(IEditorHandler handler, IEditor editor)
    {
        handler.PlatformView.Background = new ColorDrawable(Android.Graphics.Color.Transparent);
    }

    /// <summary>
    /// Applies <c>CursorColor</c> to the platform view. Only has an effect on Android API 29 or later.
    /// </summary>
    public static void MapCursorColor(IEditorHandler handler, IEditor editor)
    {
        if (editor is CustomEditor customEditor && customEditor.CursorColor != null && handler.PlatformView is Android.Widget.EditText editText)
        {
            BuildVersionCodes androidVersion = Build.VERSION.SdkInt;
            if (androidVersion >= BuildVersionCodes.Q)
            {
                editText.TextCursorDrawable.SetTint(customEditor.CursorColor.ToPlatform());
            }
        }
    }
}
