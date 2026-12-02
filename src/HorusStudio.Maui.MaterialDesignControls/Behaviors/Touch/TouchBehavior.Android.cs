namespace HorusStudio.Maui.MaterialDesignControls.Behaviors
{
	public partial class TouchBehavior
	{
        #region Attributes

        private TouchTracker? _touchTracker;

        #endregion Attributes

        /// <inheritdoc/>
        protected override void OnAttachedTo(Microsoft.Maui.Controls.View bindable, Android.Views.View platformView)
        {
            base.OnAttachedTo(bindable, platformView);

            if (bindable is ITouchableView touchableElement)
            {
                _touchTracker = new TouchTracker(platformView, touchableElement);
            }
        }

        /// <inheritdoc/>
        protected override void OnDetachedFrom(Microsoft.Maui.Controls.View bindable, Android.Views.View platformView)
        {
            base.OnDetachedFrom(bindable, platformView);

            _touchTracker?.Dispose();
            _touchTracker = null;
        }
    }
}
