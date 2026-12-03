namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed.
    /// </summary>
	public class ScaleAnimation : ITouchAnimation
    {
        /// <summary>
        /// Gets or sets the scale the target element shrinks to while it is pressed.
        /// </summary>
        public double Scale { get; set; } = 0.95;

        /// <summary>
        /// Gets or sets the duration of the press and release animations in milliseconds.
        /// </summary>
        public int Duration { get; set; } = 100;

        /// <summary>
        /// Runs the press animation on the target element, scaling it to <see cref="Scale">Scale</see>.
        /// </summary>
        /// <param name="view">Target element.</param>
        /// <returns>A task that completes when the animation ends or is replaced by the release animation.</returns>
        public Task BeginPressAnimation(View view)
        {
            if (view == null)
            {
                throw new NullReferenceException("The view parameter is required.");
            }

            // Runs inline on the UI thread (where touch events arrive) so press and release start in order
            // and the release replaces the press animation. Queuing it with Task.Run could run them reversed.
            return MainThread.InvokeOnMainThreadAsync(() =>
            {
                TouchAnimationBaseline.CaptureScale(view);
                return view.ScaleToAsync(Scale, (uint)Duration);
            });
        }

        /// <summary>
        /// Runs the release animation on the target element. It returns the view to the Scale it had before the
        /// press (rather than to a fixed 1), and does nothing when the view wasn't pressed with a scale animation.
        /// </summary>
        /// <param name="view">Target element.</param>
        /// <returns>A task that completes when the animation ends, or immediately when there was no previous press.</returns>
        public Task BeginReleaseAnimation(View view)
        {
            if (view == null)
            {
                throw new NullReferenceException("The view parameter is required.");
            }

            // Runs inline on the UI thread (where touch events arrive) so press and release start in order
            // and the release replaces the press animation. Queuing it with Task.Run could run them reversed.
            // Back to the value the view had before the press, not to a hardcoded 1.
            return MainThread.InvokeOnMainThreadAsync(() => TouchAnimationBaseline.RestoreScale(view, target => view.ScaleToAsync(target, (uint)Duration)));
        }
    }
}