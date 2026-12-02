using Foundation;
using UIKit;

namespace HorusStudio.Maui.MaterialDesignControls.Behaviors
{
    class TouchGestureRecognizer : UIGestureRecognizer
    {
        #region Attributes

        private readonly ITouchableView _touchableElement;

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
            _touchableElement.OnTouch(TouchEventType.Pressed);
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
            // Released means "tapped": a finger lifted outside the view cancels the tap, as UIButton does.
            _touchableElement.OnTouch(EndedInsideView(touches) ? TouchEventType.Released : TouchEventType.Cancelled);
            Finish();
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