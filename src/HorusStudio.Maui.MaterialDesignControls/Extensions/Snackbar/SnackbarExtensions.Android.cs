using Android.App;
using Android.Views;
using Android.Widget;
using HorusStudio.Maui.MaterialDesignControls;
using ImageButton = Android.Widget.ImageButton;
using Microsoft.Maui.Platform;
using View = Android.Views.View;

namespace Google.Android.Material.Snackbar;

public static class SnackbarExtensions
{
    public static ImageButton? CreateImageButton(this Activity activity, 
        ImageSource source, 
        int size, 
        Microsoft.Maui.Graphics.Color color, 
        Thickness padding, 
        Action? action)
    {
        var icon = source.ToDrawable(size, color);
        if (icon is null) return null;
        
        var button = new ImageButton(activity)
        {
            Id = View.GenerateViewId(),
            LayoutParameters = new LinearLayout.LayoutParams(
                ViewGroup.LayoutParams.WrapContent,
                ViewGroup.LayoutParams.WrapContent)
            {
                Gravity = GravityFlags.CenterVertical
            }
        };
        
        button.SetImageDrawable(icon);
        button.SetPadding(padding);
        button.SetBackgroundColor(Colors.Transparent.ToPlatform());
        if (action is not null)
        {
            button.Click += (sender, args) => action.Invoke();    
        }
        
        return button;
    }
    
    // SnackbarContentLayout is public, but Google considers it internal. Changing the parameter type would break this
    // public method.
#pragma warning disable XAOBS001
    public static ImageButton? AddIcon(this SnackbarContentLayout contentLayout, 
#pragma warning restore XAOBS001
        Activity activity, 
        ImageSource source,
        int size, 
        Microsoft.Maui.Graphics.Color color, 
        Thickness padding, 
        Action? action,
        int index)
    {
        var iconView = activity.CreateImageButton(source, size, color,
            padding, action);
            
        if (iconView is not null)
        {
            contentLayout.AddView(iconView, index);
        }
        
        return iconView;
    }
}