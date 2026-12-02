using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Wrapper for items defined within a <see cref="MaterialNavigationDrawer">material navigation drawer</see>.
/// </summary>
public class MaterialNavigationDrawerItem : INotifyPropertyChanged
{
    #region Attributes
    
    private string _text = null!;
    private string? _badgeText;
    private string? _headline;
    private ImageSource? _selectedLeadingIcon;
    private ImageSource? _leadingIcon;
    private bool _applyLeadingIconTintColor = true;
    private ImageSource? _selectedTrailingIcon;
    private ImageSource? _trailingIcon;
    private bool _applyTrailingIconTintColor = true;
    private bool _isSelected;
    private bool _isEnabled = true;
    private string _automationId = null!;
    private Color? _labelColor;
    private Color? _activeIndicatorLabelColor;
    
    #endregion Attributes
    
    #region Properties
    
    /// <summary>
    /// Gets or sets the text displayed for the item.
    /// </summary>
    public string Text
    {
        get => _text;
        set => SetProperty(ref _text, value);
    }

    /// <summary>
    /// Gets or sets the text for the item's badge. Optional: the badge is hidden when it is <see langword="null"/> or empty.
    /// </summary>
    public string? BadgeText
    {
        get => _badgeText;
        set => SetProperty(ref _badgeText, value);
    }

    /// <summary>
    /// Gets or sets the headline of the section the item belongs to. Optional: items with the same headline are grouped together.
    /// </summary>
    public string? Headline
    {
        get => _headline;
        set => SetProperty(ref _headline, value);
    }

    /// <summary>
    /// Gets or sets the leading icon displayed when the item is selected. Optional: when it is <see langword="null"/>, <see cref="LeadingIcon">LeadingIcon</see> is used.
    /// </summary>
    public ImageSource? SelectedLeadingIcon
    {
        get => _selectedLeadingIcon;
        set => SetProperty(ref _selectedLeadingIcon, value);
    }

    /// <summary>
    /// Gets or sets the leading icon. Optional.
    /// </summary>
    public ImageSource? LeadingIcon
    {
        get => _leadingIcon;
        set => SetProperty(ref _leadingIcon, value);
    }

    /// <summary>
    /// Gets or sets whether the leading icon applies the tint color.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool ApplyLeadingIconTintColor
    {
        get => _applyLeadingIconTintColor;
        set => SetProperty(ref _applyLeadingIconTintColor, value);
    }

    /// <summary>
    /// Gets or sets the trailing icon displayed when the item is selected. Optional: when it is <see langword="null"/>, <see cref="TrailingIcon">TrailingIcon</see> is used.
    /// </summary>
    public ImageSource? SelectedTrailingIcon
    {
        get => _selectedTrailingIcon;
        set => SetProperty(ref _selectedTrailingIcon, value);
    }

    /// <summary>
    /// Gets or sets the trailing icon. Optional.
    /// </summary>
    public ImageSource? TrailingIcon
    {
        get => _trailingIcon;
        set => SetProperty(ref _trailingIcon, value);
    }

    /// <summary>
    /// Gets or sets whether the trailing icon applies the tint color.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool ApplyTrailingIconTintColor
    {
        get => _applyTrailingIconTintColor;
        set => SetProperty(ref _applyTrailingIconTintColor, value);
    }

    /// <summary>
    /// Gets or sets whether the item is selected.
    /// </summary>
    /// <default>
    /// <see langword="false">False</see>
    /// </default>
    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }

    /// <summary>
    /// Gets or sets whether the item is enabled.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => SetProperty(ref _isEnabled, value);
    }

    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with the item's elements.
    /// </summary>
    /// <remarks>
    /// The <see cref="AutomationId">AutomationId</see> is used as a base identifier for the item's elements:
    /// - The text label uses the identifier "{AutomationId}_Text".
    /// - The leading icon uses the identifier "{AutomationId}_LeadingIcon".
    /// - The trailing icon uses the identifier "{AutomationId}_TrailingIcon".
    /// - The badge label uses the identifier "{AutomationId}_Badge".
    /// - The headline label uses the identifier "{AutomationId}_Headline".
    /// - The headline section layout uses the identifier "{AutomationId}_Section".
    /// - The item layout uses the identifier "{AutomationId}_Item".
    /// 
    /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the item.
    /// </remarks>
    public string AutomationId
    {
        get => _automationId;
        set => SetProperty(ref _automationId, value);
    }

    /// <summary>
    /// Gets or sets the label color for this item. If it is <see langword="null"/>, the drawer's <see cref="MaterialNavigationDrawer.LabelColor">LabelColor</see> is used.
    /// This color is also applied to the leading and trailing icons when <see cref="ApplyLeadingIconTintColor">ApplyLeadingIconTintColor</see> or <see cref="ApplyTrailingIconTintColor">ApplyTrailingIconTintColor</see> is <see langword="true"/>.
    /// </summary>
    public Color? LabelColor
    {
        get => _labelColor;
        set => SetProperty(ref _labelColor, value);
    }

    /// <summary>
    /// Gets or sets the label color for this item when it is selected. If it is <see langword="null"/>, the drawer's <see cref="MaterialNavigationDrawer.ActiveIndicatorLabelColor">ActiveIndicatorLabelColor</see> is used.
    /// This color is also applied to the leading and trailing icons when the item is selected and <see cref="ApplyLeadingIconTintColor">ApplyLeadingIconTintColor</see> or <see cref="ApplyTrailingIconTintColor">ApplyTrailingIconTintColor</see> is <see langword="true"/>.
    /// </summary>
    public Color? ActiveIndicatorLabelColor
    {
        get => _activeIndicatorLabelColor;
        set => SetProperty(ref _activeIndicatorLabelColor, value);
    }
    
    /// <inheritdoc />
    public event PropertyChangedEventHandler? PropertyChanged;
    
    #endregion Properties
    
    /// <summary>
    /// Determines whether the specified object is an item with the same <see cref="Headline">Headline</see> and <see cref="Text">Text</see>, ignoring case.
    /// </summary>
    /// <param name="obj">The object to compare with this item.</param>
    /// <returns><see langword="true"/> if both items have the same headline and text; otherwise, <see langword="false"/>.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is not MaterialNavigationDrawerItem toCompare)
            return false;
        
        // Compared one by one: joining them used to make ("a-b", "c") equal to ("a", "b-c"). A null value counts as empty.
        return KeyComparer.Equals(Headline ?? string.Empty, toCompare.Headline ?? string.Empty)
            && KeyComparer.Equals(Text ?? string.Empty, toCompare.Text ?? string.Empty);
    }

    /// <summary>
    /// Returns a hash code based on the item's <see cref="Headline">Headline</see> and <see cref="Text">Text</see>, ignoring case.
    /// </summary>
    /// <returns>A hash code for this item.</returns>
    public override int GetHashCode()
    {
        // Uses the same case-insensitive comparison as Equals: items that are equal must have the same hash code,
        // or dictionaries and sets don't find them.
        return HashCode.Combine(
            KeyComparer.GetHashCode(Headline ?? string.Empty),
            KeyComparer.GetHashCode(Text ?? string.Empty));
    }

    private static StringComparer KeyComparer => StringComparer.InvariantCultureIgnoreCase;

    /// <summary>
    /// Returns the item's <see cref="Text">Text</see>, or "No defined text" when it is empty.
    /// </summary>
    /// <returns>A string that represents this item.</returns>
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