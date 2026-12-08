using CoreGraphics;
using Foundation;
using UIKit;

namespace HorusStudio.Maui.MaterialDesignControls.Behaviors
{
    /// <summary>
    /// Turns the touches of an iOS or Mac Catalyst view into <see cref="TouchEventType">TouchEventType</see>s for an
    /// <see cref="ITouchableView">ITouchableView</see>.
    /// </summary>
    /// <remarks>
    /// Pressed on the first touch; Released only when the finger is lifted inside the view without having moved
    /// beyond <see cref="TouchSlop">TouchSlop</see>; Ignored once it becomes a drag or a multi-touch gesture;
    /// Cancelled otherwise. The same rules as TouchTracker on Android.
    /// </remarks>
    class TouchGestureRecognizer : UIGestureRecognizer
    {
        #region Constants

        /// <summary>
        /// Distance, in points, a finger can move before the touch stops being a tap. Close to the 8 dp Android uses.
        /// </summary>
        private const double TouchSlop = 10;

        #endregion

        #region Attributes

        private readonly ITouchableView _touchableElement;
        private CGPoint? _firstLocation;
        private bool _ignored;

        #endregion

        public TouchGestureRecognizer(ITouchableView touchableElement)
        {
            _touchableElement = touchableElement;
        }

        public override void PressesBegan(NSSet<UIPress> presses, UIPressesEvent evt)
        {
            base.PressesBegan(presses, evt);
            _touchableElement.OnTouch(TouchEventType.Pressed);
        }

        public override void TouchesBegan(NSSet touches, UIEvent evt)
        {
            base.TouchesBegan(touches, evt);

            if (_firstLocation.HasValue)
            {
                // A second finger turns the gesture into a multi-touch one, which is not a tap.
                Ignore();
                return;
            }

            _ignored = false;
            _firstLocation = LocationInWindow(touches) ?? CGPoint.Empty;
            _touchableElement.OnTouch(TouchEventType.Pressed);

            if (IsMultiTouch(evt))
            {
                Ignore();
            }
        }

        public override void TouchesMoved(NSSet touches, UIEvent evt)
        {
            base.TouchesMoved(touches, evt);

            if (_ignored || _firstLocation is not { } first || LocationInWindow(touches) is not { } location)
            {
                return;
            }

            if (IsMultiTouch(evt))
            {
                Ignore();
                return;
            }

            // Window coordinates: inside a scroll view the control moves with the finger, so its own coordinates
            // would hide the scroll.
            if (Math.Abs(location.X - first.X) > TouchSlop || Math.Abs(location.Y - first.Y) > TouchSlop)
            {
                // The finger moved: this is a scroll or drag, not a tap.
                Ignore();
            }
        }

        public override void PressesEnded(NSSet<UIPress> presses, UIPressesEvent evt)
        {
            base.PressesEnded(presses, evt);
            _touchableElement.OnTouch(TouchEventType.Released);
            Finish();
        }

        public override void TouchesEnded(NSSet touches, UIEvent evt)
        {
            base.TouchesEnded(touches, evt);
            // Released means "tapped": only when the gesture wasn't ignored and the finger was lifted inside the view.
            var isTap = !_ignored && !IsMultiTouch(evt) && EndedInsideView(touches);
            _touchableElement.OnTouch(isTap ? TouchEventType.Released : TouchEventType.Cancelled);
            Finish();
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

        private static CGPoint? LocationInWindow(NSSet touches)
        {
            return touches.AnyObject is UITouch touch ? touch.LocationInView(null) : null;
        }

        private bool IsMultiTouch(UIEvent evt)
        {
            // Counted from the event and not from the touches the recognizer gets: a view without MultipleTouchEnabled
            // only delivers the first finger, and UIKit doesn't assign a view to the second one (its View is null).
            if (View is not { } view || evt.AllTouches is not { } allTouches)
            {
                return false;
            }

            var count = 0;
            foreach (var touch in allTouches.OfType<UITouch>())
            {
                var onView = touch.View is { } touchView
                    ? touchView.IsDescendantOfView(view)
                    : view.Bounds.Contains(touch.LocationInView(view));
                if (onView && ++count > 1)
                {
                    return true;
                }
            }

            return false;
        }

        private void Finish()
        {
            // The recognizer only observes touches and never recognizes a gesture of its own, so it has to tell UIKit
            // it is done. Left in Possible it stayed active after the touch ended: on Mac Catalyst the next clicks on
            // other controls (a MaterialButton after a checkbox) were held by the system and never reached them.
            // Failed doesn't cancel the view's touches, unlike Ended, and UIKit resets the recognizer for the next one.
            if (State == UIGestureRecognizerState.Possible)
            {
                State = UIGestureRecognizerState.Failed;
            }

            ResetGesture();
        }

        public override void Reset()
        {
            base.Reset();
            // UIKit also resets the recognizer when it fails it without TouchesEnded or TouchesCancelled (e.g. another
            // recognizer won): the next touch must start a new gesture, not count as a second finger.
            ResetGesture();
        }

        private void ResetGesture()
        {
            _firstLocation = null;
            _ignored = false;
        }

        private bool EndedInsideView(NSSet touches)
        {
            if (View is not { } view || touches.AnyObject is not UITouch touch)
            {
                return true;
            }

            return view.Bounds.Contains(touch.LocationInView(view));
        }

        public override void PressesCancelled(NSSet<UIPress> presses, UIPressesEvent evt)
        {
            base.PressesCancelled(presses, evt);
            _touchableElement.OnTouch(TouchEventType.Cancelled);
            Finish();
        }

        public override void TouchesCancelled(NSSet touches, UIEvent evt)
        {
            base.TouchesCancelled(touches, evt);
            _touchableElement.OnTouch(TouchEventType.Cancelled);
            Finish();
        }

        public override void IgnoreTouch(UITouch touch, UIEvent forEvent)
        {
            base.IgnoreTouch(touch, forEvent);
            _touchableElement.OnTouch(TouchEventType.Ignored);
        }
    }
}