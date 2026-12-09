namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Provides data for the <see cref="MaterialChip.Clicked">MaterialChip.Clicked</see> event.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public class IsSelectedEventArgs : EventArgs
{
    /// <summary>
    /// Gets whether the chip is selected.
    /// </summary>
    public bool IsSelected { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="IsSelectedEventArgs">IsSelectedEventArgs</see> class.
    /// </summary>
    /// <param name="isSelected">Whether the chip is selected.</param>
    public IsSelectedEventArgs(bool isSelected)
    {
        IsSelected = isSelected;
    }
}