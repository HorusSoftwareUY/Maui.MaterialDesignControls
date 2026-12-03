namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Provides data for the <see cref="MaterialSegmentedButton.SelectionChanged">SelectionChanged</see> event.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public class SegmentedButtonSelectedEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the selected items when <see cref="MaterialSegmentedButton.AllowMultiSelect">AllowMultiSelect</see> is <see langword="true"/>; otherwise, <see langword="null"/>.
        /// </summary>
        public IEnumerable<MaterialSegmentedButtonItem>? SelectedItems { get; private set; }

        /// <summary>
        /// Gets the selected item when <see cref="MaterialSegmentedButton.AllowMultiSelect">AllowMultiSelect</see> is <see langword="false"/>; otherwise, <see langword="null"/>.
        /// </summary>
        public MaterialSegmentedButtonItem? SelectedItem { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SegmentedButtonSelectedEventArgs">SegmentedButtonSelectedEventArgs</see> class for multiple selection.
        /// </summary>
        /// <param name="selectedItems">The selected items.</param>
        public SegmentedButtonSelectedEventArgs(IEnumerable<MaterialSegmentedButtonItem> selectedItems)
        {
            SelectedItems = selectedItems;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SegmentedButtonSelectedEventArgs">SegmentedButtonSelectedEventArgs</see> class for single selection.
        /// </summary>
        /// <param name="selectedItem">The selected item.</param>
        public SegmentedButtonSelectedEventArgs(MaterialSegmentedButtonItem? selectedItem)
        {
            SelectedItem = selectedItem;
        }
    }
}