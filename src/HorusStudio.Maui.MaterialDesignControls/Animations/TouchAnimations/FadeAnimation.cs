namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Represents an animation that simulates a "fade" effect by changing the opacity of the target element.
    /// </summary>
	public class FadeAnimation : ITouchAnimation
	{
        /// <summary>
        /// Gets or sets the opacity the target element fades to while it is pressed.
        /// </summary>
        public double Opacity { get; set; } = 0.6;

        /// <summary>
        /// Gets or sets the duration of the press and release animations in milliseconds.
        /// </summary>
        public int Duration { get; set; } = 100;

        /// <summary>
        /// Runs the press animation on the target element, fading it to <see cref="Opacity">Opacity</see>.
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
                TouchAnimationBaseline.CaptureOpacity(view);
                return view.FadeToAsync(Opacity, (uint)Duration);
            });
        }

        /// <summary>
        /// Runs the release animation on the target element. It returns the view to the Opacity it had before the
        /// press (rather than to a fixed 1), and does nothing when the view wasn't pressed with a fade animation.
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
            return MainThread.InvokeOnMainThreadAsync(() => TouchAnimationBaseline.RestoreOpacity(view, target => view.FadeToAsync(target, (uint)Duration)));
        }
    }
}