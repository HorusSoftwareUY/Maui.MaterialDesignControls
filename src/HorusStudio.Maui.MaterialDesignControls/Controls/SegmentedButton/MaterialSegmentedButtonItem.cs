using System.ComponentModel;
using System.Runtime.CompilerServices;
using HorusStudio.Maui.MaterialDesignControls.Utils;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Represents the model for a segment rendered inside the <see cref="MaterialSegmentedButton">MaterialSegmentedButton</see> control.
    /// </summary>
    /// <remarks>Two items are considered equal when their <see cref="Text">Text</see> values match, ignoring case.</remarks>
    public class MaterialSegmentedButtonItem : INotifyPropertyChanged
    {
        #region Attributes

        private string? _text;
        private ImageSource? _selectedIcon;
        private ImageSource? _unselectedIcon;
        private bool _applyIconTintColor = true;
        private bool _isSelected = false;
        private string _automationId = null!;

        #endregion Attributes

        #region Properties

        /// <summary>
        /// Gets or sets the text displayed on the segment.
        /// </summary>
        public string? Text
        {
            get => _text;
            set => SetProperty(ref _text, value);
        }

        /// <summary>
        /// Gets or sets the icon displayed on the segment when it's selected.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ImageSource? SelectedIcon
        {
            get => _selectedIcon;
            set => SetProperty(ref _selectedIcon, value);
        }

        /// <summary>
        /// Gets or sets the icon displayed on the segment when it isn't selected.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ImageSource? UnselectedIcon
        {
            get => _unselectedIcon;
            set => SetProperty(ref _unselectedIcon, value);
        }

        /// <summary>
        /// Gets or sets whether the icon applies the tint color.
        /// </summary>
        /// <default>
        /// <see langword="true"/>
        /// </default>
        public bool ApplyIconTintColor
        {
            get => _applyIconTintColor;
            set => SetProperty(ref _applyIconTintColor, value);
        }

        /// <summary>
        /// Gets whether the segment is selected.
        /// </summary>
        /// <default>
        /// <see langword="false"/>
        /// </default>
        public bool IsSelected
        {
            get => _isSelected;
            internal set => SetProperty(ref _isSelected, value);
        }

        /// <summary>
        /// Gets or sets a value that allows the automation framework to find and interact with this segment.
        /// </summary>
        /// <remarks>
        /// With the default item template, it's applied to the segment's label.
        /// </remarks>
        public string AutomationId
        {
            get => _automationId;
            set => SetProperty(ref _automationId, value);
        }

        /// <inheritdoc />
        public event PropertyChangedEventHandler? PropertyChanged;

        #endregion Properties

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialSegmentedButtonItem">MaterialSegmentedButtonItem</see> class.
        /// </summary>
        /// <param name="text">The text displayed on the segment. It should be non-empty and unique, since items are compared by text.</param>
        public MaterialSegmentedButtonItem(string text)
        {
            Text = text;

            if (string.IsNullOrEmpty(Text))
                Logger.Debug($"The {nameof(MaterialSegmentedButtonItem)} has no assigned text. It is recommended to set a non-null and non-empty value.");
        }

        /// <summary>
        /// Determines whether the specified object is a <see cref="MaterialSegmentedButtonItem">MaterialSegmentedButtonItem</see> with the same <see cref="Text">Text</see>, ignoring case.
        /// </summary>
        /// <param name="obj">The object to compare with this item.</param>
        /// <returns><see langword="true"/> if both items have the same text; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object? obj)
        {
            if (obj is not MaterialSegmentedButtonItem toCompare)
                return false;

            var key = Text != null ? Text : string.Empty;
            var keyToCompare = toCompare.Text;
            return key.Equals(keyToCompare, System.StringComparison.InvariantCultureIgnoreCase);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return HashCode.Combine(Text);
        }

        /// <summary>
        /// Returns the item <see cref="Text">Text</see>, or "No defined text" when it's empty.
        /// </summary>
        /// <returns>The text of the item.</returns>
        public override string ToString() =>
            string.IsNullOrWhiteSpace(Text) ? "No defined text" : Text;

        private void SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
        {
            if (EqualityComparer<T>.Default.Equals(backingStore, value))
                return;

            backingStore = value;
            OnPropertyChanged(propertyName);
        }

        private void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}