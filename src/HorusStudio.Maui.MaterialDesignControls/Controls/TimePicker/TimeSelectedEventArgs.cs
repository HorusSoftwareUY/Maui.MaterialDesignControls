namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Provides data for the <see cref="MaterialTimePicker.TimeSelected">MaterialTimePicker.TimeSelected</see> event.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public class TimeSelectedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the previously selected time, or <see langword="null"/> if there was none.
    /// </summary>
    public TimeSpan? OldValue { get; private set; }
    /// <summary>
    /// Gets the newly selected time, or <see langword="null"/> if it was cleared.
    /// </summary>
    public TimeSpan? NewValue { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TimeSelectedEventArgs">TimeSelectedEventArgs</see> class.
    /// </summary>
    /// <param name="oldValue">The previously selected time.</param>
    /// <param name="newValue">The newly selected time.</param>
    public TimeSelectedEventArgs(TimeSpan? oldValue, TimeSpan? newValue)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }
}