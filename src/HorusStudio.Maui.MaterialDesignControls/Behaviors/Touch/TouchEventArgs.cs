namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Provides data for the <see cref="ITouchableView.Touch">ITouchableView.Touch</see> event.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public class TouchEventArgs : EventArgs
{
    /// <summary>
    /// Gets the type of the touch event.
    /// </summary>
    public TouchEventType TouchEventType { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TouchEventArgs">TouchEventArgs</see> class.
    /// </summary>
    /// <param name="touchEventType">Type of the touch event.</param>
    public TouchEventArgs(TouchEventType touchEventType)
    {
        TouchEventType = touchEventType;
    }
}