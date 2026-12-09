using System.ComponentModel;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Defines a view that can be grouped with a <see cref="MaterialViewGroup">MaterialViewGroup</see>.
/// </summary>
public interface IGroupableView
{
    /// <summary>
    /// Gets the value that identifies this view within its group.
    /// </summary>
    object? Value { get; }

    /// <summary>
    /// Gets or sets whether the view is selected.
    /// </summary>
    bool IsSelected { get; set; }

    /// <summary>
    /// Occurs when a property of the groupable view changes, or when the user asks to change its selection, so that the group can react.
    /// </summary>
    /// <remarks>This event should be raised when <see cref="Value">Value</see> changes. When the user taps a grouped view, it is raised with <see cref="IsSelected">IsSelected</see> as the property name instead of changing the selection, and the group decides whether to change it.</remarks>
    event EventHandler<GroupableViewPropertyChangedEventArgs>? GroupableViewPropertyChanged;
}