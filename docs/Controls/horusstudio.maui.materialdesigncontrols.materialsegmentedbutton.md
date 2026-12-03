# MaterialSegmentedButton

Segmented buttons help people select options, switch views, or sort elements, and follow Material Design Guidelines. [See more](https://m3.material.io/components/segmented-buttons/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialSegmentedButton → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSegmentedButton.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialSegmentedButton
    ItemsSource="{Binding Items}"
    SelectionCommand="{Binding OnItemSelectedCommand}"
    Type="Outlined"/>
```

### C# sample

```csharp
var segmentedButtons = new MaterialSegmentedButton
{
    SelectionCommand = OnItemSelectedCommand,
    ItemsSource = Items,
    Type = MaterialSegmentedButtonType.Outlined
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SegmentedButtonsPage.xaml)

## Properties

### <a id="properties-allowmultiselect"/>**AllowMultiSelect**

Gets or sets whether the segmented button allows multiple selection.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets the background color for the segmented button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Surface - Dark: MaterialDarkTheme.Surface

Remarks: This property has no effect if Type is set to Outlined.

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets the border color for the segmented button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Outline - Dark: MaterialDarkTheme.Outline

Remarks: This property has no effect if BorderWidth is set to 0.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the width of the border, in device-independent units.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 1

Remarks: This property has no effect if type is set to Filled.

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the segmented button.
 This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: CornerRadius(16)

<br>

### <a id="properties-heightrequest"/>**HeightRequest**

Gets or sets the desired height override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 40

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the segmented button is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-itemssource"/>**ItemsSource**

Gets or sets the items that define the segments.
 This is a bindable property.

Property type: [IEnumerable&lt;MaterialSegmentedButtonItem&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

Default value: null

<br>

### <a id="properties-itemtemplate"/>**ItemTemplate**

Gets or sets the template used to render each item from ItemsSource.
 This is a bindable property.

Property type: [DataTemplate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.datatemplate)<br>

Default value: null

Remarks: When null, each item is rendered with a MaterialSegmentedButtonItemView.

<br>

### <a id="properties-selecteditem"/>**SelectedItem**

Gets or sets the selected segment.
 This is a bindable property.

Property type: MaterialSegmentedButtonItem<br>

Default value: null

Remarks: Used only when AllowMultiSelect is false.

<br>

### <a id="properties-selecteditems"/>**SelectedItems**

Gets or sets the selected segments.
 This is a bindable property.

Property type: [IEnumerable&lt;MaterialSegmentedButtonItem&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

Default value: An empty collection

Remarks: Used only when AllowMultiSelect is true.

<br>

### <a id="properties-selectioncommand"/>**SelectionCommand**

Gets or sets the command invoked when the selection of the segmented button changes.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command parameter is the selected items (SelectedItems, an [IEnumerable](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1) of MaterialSegmentedButtonItem) when AllowMultiSelect is true; otherwise, it's the selected item (SelectedItem).

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when a segment is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when a segment is touched.
 The animation runs when the segment is pressed and reverts when it's released.
 This is a bindable property.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

Default value: MaterialAnimation.TouchAnimationType (TouchAnimationTypes.Fade unless configured)

<br>

### <a id="properties-type"/>**Type**

Gets or sets the segmented button type.
 This is a bindable property.

Property type: MaterialSegmentedButtonType<br>

| Name | Value | Description |
| --- | --: | --- |
| Outlined | 0 | Outlined segmented button. |
| Filled | 1 | Filled segmented button. |

Default value: MaterialSegmentedButtonType.Outlined

<br>

## Events

### <a id="events-selectionchanged"/>**SelectionChanged**

Occurs when the selection of the segmented button changes. It's raised after SelectionCommand runs.

<br>

### <a id="events-touch"/>**Touch**

Occurs when a segment is touched: pressed, released, cancelled or ignored.
 The sender is the touched segment.

<br>

## Known issues and pending features

* [iOS] FontAttributes doesn't work (MAUI issue).
 * [iOS] TextDecorations doesn't work correctly when different values are set for different VisualStates.
