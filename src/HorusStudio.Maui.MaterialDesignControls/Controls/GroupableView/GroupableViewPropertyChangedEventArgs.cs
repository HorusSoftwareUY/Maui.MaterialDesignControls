namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Provides data for the <see cref="IGroupableView.GroupableViewPropertyChanged">IGroupableView.GroupableViewPropertyChanged</see> event.
/// </summary>
public class GroupableViewPropertyChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the name of the property that changed, or that the view asks the group to change.
    /// </summary>
    public string PropertyName { get; private set; }

    /// <summary>
    /// Gets the old value of the property.
    /// </summary>
    public object OldValue { get; private set; }

    /// <summary>
    /// Gets the new value of the property.
    /// </summary>
    public object NewValue { get; private set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="GroupableViewPropertyChangedEventArgs">GroupableViewPropertyChangedEventArgs</see> class.
    /// </summary>
    /// <param name="propertyName">The name of the property.</param>
    /// <param name="oldValue">The old value of the property.</param>
    /// <param name="newValue">The new value of the property.</param>
    public GroupableViewPropertyChangedEventArgs(string propertyName, object oldValue, object newValue)
    {
        PropertyName = propertyName;
        OldValue = oldValue;
        NewValue = newValue;
    }
}