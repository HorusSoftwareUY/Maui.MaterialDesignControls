namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Represents an animation that creates a "jump" effect by translating the target element along the Y-axis.
    /// </summary>
    public class JumpAnimation : IErrorAnimation
    {
        /// <summary>
        /// Gets or sets the vertical offset of the jump in device-independent units. Negative values move the element up.
        /// </summary>
        public double Movement { get; set; } = -25;

        /// <summary>
        /// Gets or sets the duration of the animation in milliseconds. <see cref="ErrorAnimationTypes.Jump">ErrorAnimationTypes.Jump</see> uses 1200 ms.
        /// </summary>
        public int Duration { get; set; } = 1000;

        /// <summary>
        /// Runs the animation on the target element.
        /// </summary>
        /// <param name="validableView">Target element.</param>
        /// <returns>A task that completes once the animation has been started; it doesn't wait for the animation to end.</returns>
        public Task BeginAnimation(IValidableView validableView)
        {
            if (validableView == null)
            {
                throw new NullReferenceException("The view parameter is required.");
            }

            return Task.Run(() =>
            {
                MainThreadExtensions.SafeRunOnUiThreadAsync(async () =>
                {
                    if (validableView is View view)
                    {
                        view.Animate(nameof(JumpAnimation), GetAnimation(view), 16, Convert.ToUInt32(Duration));
                    }
                });
            });
        }

        private Animation GetAnimation(View view)
        {
            var animation = new Animation();

            var originalTranslationY = view.TranslationY;
            var targetTranslationY = view.TranslationY + Movement;

            animation.WithConcurrent(
              (f) => view.TranslationY = f,
              view.TranslationY, targetTranslationY,
              Easing.Linear, 0, 0.6);

            animation.WithConcurrent(
             (f) => view.TranslationY = f,
             targetTranslationY, originalTranslationY,
             Easing.Linear, 0.6, 1.0);

            return animation;
        }
    }
}