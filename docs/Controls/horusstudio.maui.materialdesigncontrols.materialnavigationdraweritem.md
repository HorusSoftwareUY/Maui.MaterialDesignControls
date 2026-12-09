# MaterialNavigationDrawerItem

Wrapper for items defined within a material navigation drawer.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialNavigationDrawerItem → [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)

<br>

## Properties

### <a id="properties-activeindicatorlabelcolor"/>**ActiveIndicatorLabelColor**

Gets or sets the label color for this item when it is selected. If it is null, the drawer's ActiveIndicatorLabelColor is used.
 This color is also applied to the leading and trailing icons when the item is selected and ApplyLeadingIconTintColor or ApplyTrailingIconTintColor is true.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

<br>

### <a id="properties-applyleadingicontintcolor"/>**ApplyLeadingIconTintColor**

Gets or sets whether the leading icon applies the tint color.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-applytrailingicontintcolor"/>**ApplyTrailingIconTintColor**

Gets or sets whether the trailing icon applies the tint color.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with the item's elements.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: The AutomationId is used as a base identifier for the item's elements:
 - The text label uses the identifier "{AutomationId}_Text".
 - The leading icon uses the identifier "{AutomationId}_LeadingIcon".
 - The trailing icon uses the identifier "{AutomationId}_TrailingIcon".
 - The badge label uses the identifier "{AutomationId}_Badge".
 - The headline label uses the identifier "{AutomationId}_Headline".
 - The headline section layout uses the identifier "{AutomationId}_Section".
 - The item layout uses the identifier "{AutomationId}_Item".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the item.

<br>

### <a id="properties-badgetext"/>**BadgeText**

Gets or sets the text for the item's badge. Optional: the badge is hidden when it is null or empty.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

<br>

### <a id="properties-headline"/>**Headline**

Gets or sets the headline of the section the item belongs to. Optional: items with the same headline are grouped together.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the item is enabled.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-isselected"/>**IsSelected**

Gets or sets whether the item is selected.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-labelcolor"/>**LabelColor**

Gets or sets the label color for this item. If it is null, the drawer's LabelColor is used.
 This color is also applied to the leading and trailing icons when ApplyLeadingIconTintColor or ApplyTrailingIconTintColor is true.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

<br>

### <a id="properties-leadingicon"/>**LeadingIcon**

Gets or sets the leading icon. Optional.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

<br>

### <a id="properties-selectedleadingicon"/>**SelectedLeadingIcon**

Gets or sets the leading icon displayed when the item is selected. Optional: when it is null, LeadingIcon is used.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

<br>

### <a id="properties-selectedtrailingicon"/>**SelectedTrailingIcon**

Gets or sets the trailing icon displayed when the item is selected. Optional: when it is null, TrailingIcon is used.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text displayed for the item.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

<br>

### <a id="properties-trailingicon"/>**TrailingIcon**

Gets or sets the trailing icon. Optional.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

<br>
