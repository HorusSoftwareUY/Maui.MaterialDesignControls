namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Types of animations available for touchable views.
    /// </summary>
    public enum TouchAnimationTypes
    {
        /// <summary>None: No animation runs.</summary>
        None, 
        /// <summary>Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element.</summary>
        Fade, 
        /// <summary>Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed.</summary>
        Scale,
        /// <summary>Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released.</summary>
        Bounce,
    }
}