namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Provides data for the <see cref="MaterialRating.ValueChanged">MaterialRating.ValueChanged</see> event.
    /// </summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    public class MaterialRatingSelectedEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the new value of the rating.
        /// </summary>
        public int NewValue { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialRatingSelectedEventArgs">MaterialRatingSelectedEventArgs</see> class.
        /// </summary>
        /// <param name="newValue">The new value of the rating.</param>
		public MaterialRatingSelectedEventArgs(int newValue)
		{
            NewValue = newValue;
        }
	}
}