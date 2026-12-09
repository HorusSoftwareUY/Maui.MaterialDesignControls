using System.Runtime.CompilerServices;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Remembers the opacity and scale a view had before a touch animation changed them, so the release animation
    /// goes back to that value instead of a hardcoded 1 (an Opacity="0.5" set by the developer must survive a tap).
    /// </summary>
    /// <remarks>Only used from the UI thread.</remarks>
    internal static class TouchAnimationBaseline
    {
        private sealed class State
        {
            public double Value;
            public bool Pressed;
            public bool Releasing;
            public int Generation;
        }

        private static readonly ConditionalWeakTable<View, State> OpacityStates = new();
        private static readonly ConditionalWeakTable<View, State> ScaleStates = new();

        internal static void CaptureOpacity(View view) => Capture(OpacityStates, view.Opacity, view);

        internal static void CaptureScale(View view) => Capture(ScaleStates, view.Scale, view);

        internal static Task RestoreOpacity(View view, Func<double, Task> animate) => Restore(OpacityStates, view, animate);

        internal static Task RestoreScale(View view, Func<double, Task> animate) => Restore(ScaleStates, view, animate);

        private static void Capture(ConditionalWeakTable<View, State> states, double current, View view)
        {
            var state = states.GetOrCreateValue(view);

            // A press while the previous release is still animating would read a value halfway back:
            // keep the baseline captured by the first press instead.
            if (!state.Pressed && !state.Releasing)
            {
                state.Value = current;
            }

            state.Pressed = true;
            state.Generation++;
        }

        private static async Task Restore(ConditionalWeakTable<View, State> states, View view, Func<double, Task> animate)
        {
            // Nothing to restore when there was no press (e.g. a release on a disabled control).
            if (!states.TryGetValue(view, out var state) || !state.Pressed)
            {
                return;
            }

            state.Pressed = false;
            state.Releasing = true;
            var generation = state.Generation;
            try
            {
                await animate(state.Value);
            }
            finally
            {
                // A new press during this release took over the state: leave it to that gesture.
                if (state.Generation == generation)
                {
                    state.Releasing = false;
                }
            }
        }
    }
}
