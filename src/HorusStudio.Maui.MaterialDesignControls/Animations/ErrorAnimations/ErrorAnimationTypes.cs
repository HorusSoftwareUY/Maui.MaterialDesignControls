namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Types of animations available for error scenarios. The predefined animations run with their default settings, except for the duration, which is given for each value.
    /// </summary>
	public enum ErrorAnimationTypes
	{
        /// <summary>None: No animation runs.</summary>
        None,
        /// <summary>Shake: Represents an animation that simulates a "shake" effect by moving the target element back and forth along the X-axis. It runs for 1500 ms.</summary>
        Shake,
        /// <summary>Heart: Represents an animation that performs a "heartbeat" effect by scaling the target element in a pulsating manner. It runs for 1200 ms.</summary>
        Heart,
        /// <summary>Jump: Represents an animation that creates a "jump" effect by translating the target element along the Y-axis. It runs for 1200 ms.</summary>
        Jump,
    }
}