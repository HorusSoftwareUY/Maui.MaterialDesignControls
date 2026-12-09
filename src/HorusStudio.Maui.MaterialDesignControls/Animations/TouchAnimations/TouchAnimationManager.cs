using HorusStudio.Maui.MaterialDesignControls.Behaviors;

namespace HorusStudio.Maui.MaterialDesignControls
{
    internal static class TouchAnimationManager
    {
        /// <summary>
        /// Starts the touch animation for the gesture and returns immediately.
        /// </summary>
        /// <remarks>
        /// Touch events arrive on the UI thread, so the animation starts synchronously and in the same order as
        /// the gestures: a release always replaces the press animation instead of racing it. The caller doesn't
        /// wait for the animation to finish, so events and commands aren't delayed by it.
        /// </remarks>
        internal static void Animate(View view, TouchEventType gestureType)
        {
            if (view is not ITouchableView touchableElement)
            {
                return;
            }

            switch (gestureType)
            {
                case TouchEventType.Pressed:
                    if (touchableElement.IsEnabled)
                    {
                        Run(view, GetAnimation(touchableElement), static (animation, target) => animation.BeginPressAnimation(target));
                    }
                    break;
                case TouchEventType.Cancelled:
                case TouchEventType.Released:
                case TouchEventType.Ignored:
                    Run(view, GetAnimation(touchableElement), static (animation, target) => animation.BeginReleaseAnimation(target));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(gestureType), gestureType, null);
            }
        }

        private static ITouchAnimation? GetAnimation(ITouchableView touchableElement)
        {
            if (touchableElement.TouchAnimation != null)
            {
                return touchableElement.TouchAnimation;
            }

            return touchableElement.TouchAnimationType switch
            {
                TouchAnimationTypes.Fade => new FadeAnimation(),
                TouchAnimationTypes.Scale => new ScaleAnimation(),
                TouchAnimationTypes.Bounce => new BounceAnimation(),
                _ => null
            };
        }

        private static async void Run(View view, ITouchAnimation? animation, Func<ITouchAnimation, View, Task> begin)
        {
            if (animation == null)
            {
                return;
            }

            try
            {
                // Starts synchronously up to the animation's first await; only the completion is awaited here.
                await begin(animation, view);
            }
            catch (Exception ex)
            {
                Utils.Logger.LogException("ERROR running touch animation", ex, view);
            }
        }
    }
}
