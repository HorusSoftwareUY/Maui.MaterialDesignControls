namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// The ITouchAnimation interface serves as a base for touch animations. Implement it to define a custom touch animation.
    /// </summary>
    public interface ITouchAnimation
    {
        /// <summary>
        /// Runs the animation on the target element when the user presses the view.
        /// </summary>
        /// <param name="view">Target element.</param>
        /// <returns>A task that completes when the animation ends.</returns>
        Task BeginPressAnimation(View view);

        /// <summary>
        /// Runs the animation that reverts the press animation when the touch is released, cancelled or ignored.
        /// </summary>
        /// <param name="view">Target element.</param>
        /// <returns>A task that completes when the animation ends.</returns>
        Task BeginReleaseAnimation(View view);
    }
}