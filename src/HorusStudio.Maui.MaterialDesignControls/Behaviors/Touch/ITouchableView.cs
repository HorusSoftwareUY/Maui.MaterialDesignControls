using System.Windows.Input;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// The ITouchableView interface serves as a base for touchable views.
    /// </summary>
	public interface ITouchableView
	{
        /// <summary>
        /// Invoked when a touch event occurs on the view. It updates the gesture state of the view.
        /// </summary>
        /// <param name="touchEventType">Type of the touch event that occurred.</param>
        void OnTouch(TouchEventType touchEventType);

        /// <summary>
        /// Raised for each touch event on the view (pressed, released, cancelled or ignored).
        /// </summary>
        event EventHandler<TouchEventArgs>? Touch;

        /// <summary>
        /// Gets or sets whether the view is enabled. The press animation only runs when the view is enabled.
        /// </summary>
        bool IsEnabled { get; set; }

        /// <summary>
        /// Gets or sets the animation type to be executed when the view is pressed. It is reverted when the touch ends.
        /// </summary>
        TouchAnimationTypes TouchAnimationType { get; set; }

        /// <summary>
        /// Gets or sets a custom animation to be executed when the view is pressed. It is reverted when the touch ends. When set, it takes precedence over <see cref="TouchAnimationType">TouchAnimationType</see>.
        /// </summary>
        ITouchAnimation TouchAnimation { get; set; }
    }

    /// <summary>
    /// Types of touch events.
    /// </summary>
    public enum TouchEventType
    {
        /// <summary>Pressed: The touch started on the view.</summary>
        Pressed,
        /// <summary>Released: The finger was lifted inside the view without scrolling (a tap).</summary>
        Released,
        /// <summary>Cancelled: The finger was lifted outside the view, or the system cancelled the touch.</summary>
        Cancelled,
        /// <summary>Ignored: The touch became a scroll, a drag or a multi-touch gesture.</summary>
        Ignored
    }
}