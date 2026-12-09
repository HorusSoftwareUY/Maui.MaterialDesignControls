namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// The IErrorAnimation interface serves as a base for error animations. Implement it to define a custom error animation.
    /// </summary>
	public interface IErrorAnimation
	{
        /// <summary>
        /// Gets or sets the duration of the animation in milliseconds.
        /// </summary>
        int Duration { get; set; }

        /// <summary>
        /// Runs the animation on the target element.
        /// </summary>
        /// <param name="validableView">Target element.</param>
        /// <returns>A task that represents the animation. The built-in animations complete it once the animation has been started.</returns>
        Task BeginAnimation(IValidableView validableView);
    }
}