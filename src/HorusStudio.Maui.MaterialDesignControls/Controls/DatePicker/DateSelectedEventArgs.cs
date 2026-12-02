namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Provides data for the <see cref="MaterialDatePicker.DateSelected">MaterialDatePicker.DateSelected</see> event.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public class DateSelectedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the previously selected date, or <see langword="null"/> if there was none.
    /// </summary>
    public DateTime? OldValue { get; private set; }
    /// <summary>
    /// Gets the newly selected date, or <see langword="null"/> if it was cleared.
    /// </summary>
    public DateTime? NewValue { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DateSelectedEventArgs">DateSelectedEventArgs</see> class.
    /// </summary>
    /// <param name="oldValue">The previously selected date.</param>
    /// <param name="newValue">The newly selected date.</param>
    public DateSelectedEventArgs(DateTime? oldValue, DateTime? newValue)
    {
        OldValue = oldValue;
        NewValue = newValue;
    }
}