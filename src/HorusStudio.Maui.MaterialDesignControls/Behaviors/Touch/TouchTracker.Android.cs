using Android.Views;

namespace HorusStudio.Maui.MaterialDesignControls.Behaviors
{
    /// <summary>
    /// Turns the raw touch events of an Android view into <see cref="TouchEventType">TouchEventType</see>s for an <see cref="ITouchableView">ITouchableView</see>.
    /// </summary>
    /// <remarks>
    /// Pressed on down; Released only when the finger is lifted inside the view without having moved beyond the touch
    /// slop; Ignored once it becomes a scroll or a multi-touch gesture; Cancelled otherwise.
    /// </remarks>
    internal sealed class TouchTracker : IDisposable
    {
        private readonly Android.Views.View _view;
        private readonly ITouchableView _touchableElement;
        private readonly bool _consumeEvents;
        private float? _firstX;
        private float? _firstY;
        private bool _ignored;
        private bool _disposed;

        /// <param name="view">Native view whose touches are tracked.</param>
        /// <param name="touchableElement">Receives the touch events.</param>
        /// <param name="consumeEvents">
        /// Whether the tracker consumes the events. Pass <see langword="false"/> to let the view handle them too,
        /// e.g. to keep its own click, which is also what accessibility services (TalkBack) activate.
        /// </param>
        public TouchTracker(Android.Views.View view, ITouchableView touchableElement, bool consumeEvents = true)
        {
            _view = view;
            _touchableElement = touchableElement;
            _consumeEvents = consumeEvents;
            _view.Touch += OnViewOnTouch;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _view.Touch -= OnViewOnTouch;
        }

        private void OnViewOnTouch(object? sender, Android.Views.View.TouchEventArgs e)
        {
            e.Handled = _consumeEvents;

            var motionEvent = e.Event;
            if (motionEvent == null)
            {
                return;
            }

            switch (motionEvent.ActionMasked)
            {
                case MotionEventActions.Down:
                    // A new gesture starts: reset the state of the previous one.
                    _ignored = false;
                    _firstX = motionEvent.GetX();
                    _firstY = motionEvent.GetY();
                    _touchableElement.OnTouch(TouchEventType.Pressed);
                    break;

                case MotionEventActions.Move:
                    if (!_ignored && _firstX.HasValue && _firstY.HasValue)
                    {
                        var touchSlop = GetTouchSlop();
                        var deltaX = Math.Abs(motionEvent.GetX() - _firstX.Value);
                        var deltaY = Math.Abs(motionEvent.GetY() - _firstY.Value);
                        if (deltaX > touchSlop || deltaY > touchSlop)
                        {
                            // The finger moved: this is a scroll or drag, not a tap.
                            Ignore();
                        }
                    }
                    break;

                case MotionEventActions.Pointer1Down:
                    // A second finger turns the gesture into a multi-touch one, which is not a tap.
                    Ignore();
                    break;

                case MotionEventActions.Up:
                    // Released means "tapped": only when the gesture wasn't ignored and ended inside the view.
                    var isTap = !_ignored && IsInsideView(motionEvent.GetX(), motionEvent.GetY());
                    _touchableElement.OnTouch(isTap ? TouchEventType.Released : TouchEventType.Cancelled);
                    ResetGesture();
                    break;

                case MotionEventActions.Cancel:
                    _touchableElement.OnTouch(TouchEventType.Cancelled);
                    ResetGesture();
                    break;

                default:
                    // Mouse buttons (ButtonPress/ButtonRelease come along with Down/Up), hover,
                    // secondary pointers going up, etc. don't start or end a tap.
                    break;
            }
        }

        private void Ignore()
        {
            if (_ignored)
            {
                return;
            }

            _ignored = true;
            _touchableElement.OnTouch(TouchEventType.Ignored);
        }

        private void ResetGesture()
        {
            _ignored = false;
            _firstX = null;
            _firstY = null;
        }

        private float GetTouchSlop()
        {
            // Android's own threshold (in px, already scaled by density) to tell a tap from a scroll.
            var context = _view.Context;
            return context != null ? ViewConfiguration.Get(context)?.ScaledTouchSlop ?? 10 : 10;
        }

        private bool IsInsideView(float x, float y)
        {
            // Event coordinates are relative to the view that receives it.
            return x >= 0 && y >= 0 && x <= _view.Width && y <= _view.Height;
        }
    }
}
