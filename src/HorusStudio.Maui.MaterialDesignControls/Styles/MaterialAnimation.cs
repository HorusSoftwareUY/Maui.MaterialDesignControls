namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// MaterialAnimation allows for configuring animations used in the interactions and visual reactions of controls, enhancing the smoothness and appeal of the user interface.
    /// </summary>
    public static class MaterialAnimation
    {
        /// <summary>
        /// Gets or sets the default animation that touchable controls run when they are pressed.
        /// </summary>
        /// <default><see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see></default>
        public static TouchAnimationTypes TouchAnimationType { get; set; } = TouchAnimationTypes.Fade;

        /// <summary>
        /// Gets or sets the default animation that validable controls run when they have an error.
        /// </summary>
        /// <default><see cref="ErrorAnimationTypes.None">ErrorAnimationTypes.None</see></default>
        public static ErrorAnimationTypes ErrorAnimationType { get; set; } = ErrorAnimationTypes.None;

        internal static void Configure(MaterialAnimationOptions options)
        {
            if (options.ErrorAnimationType != null) ErrorAnimationType = options.ErrorAnimationType.Value;
            if (options.TouchAnimationType != null) TouchAnimationType = options.TouchAnimationType.Value;
        }
    }
}