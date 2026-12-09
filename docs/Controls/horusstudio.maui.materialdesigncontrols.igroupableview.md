# IGroupableView

Defines a view that can be grouped with a MaterialViewGroup.

Namespace: HorusStudio.Maui.MaterialDesignControls

<br>

## Properties

### <a id="properties-isselected"/>**IsSelected**

Gets or sets whether the view is selected.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

<br>

### <a id="properties-value"/>**Value**

Gets the value that identifies this view within its group.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

<br>

## Events

### <a id="events-groupableviewpropertychanged"/>**GroupableViewPropertyChanged**

Occurs when a property of the groupable view changes, or when the user asks to change its selection, so that the group can react.

Remarks: This event should be raised when Value changes. When the user taps a grouped view, it is raised with IsSelected as the property name instead of changing the selection, and the group decides whether to change it.

<br>
