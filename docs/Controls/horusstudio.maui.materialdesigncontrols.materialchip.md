# MaterialChip

Chips help people enter information, make selections, filter content, or trigger actions and follow Material Design Guidelines. [See more.](https://m3.material.io/components/chips/overview)

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialChip → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

Remarks: The [MaterialViewGroup](horusstudio.maui.materialdesigncontrols.materialviewgroup.md) class allows grouping chips, providing control over the selection type (Single or Multiple), item selection through bindings, and commands that trigger when the selection changes.

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialChip.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialChip
       Type="Normal"
       LeadingIcon="plus.png"
       Text="Suggestion both"
       TrailingIcon="horus_logo.png"/>
```

### C# sample

```csharp
var chip = new MaterialChip
{
    Type = MaterialChipType.Normal,
    LeadingIcon = "plus.png",
    Text = "Suggestion both",
    TrailingIcon = "horus_logo.png"
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/ChipsPage.xaml)

## Properties

### <a id="properties-applyleadingicontintcolor"/>**ApplyLeadingIconTintColor**

Gets or sets whether the leading icon uses the tint color.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-applytrailingicontintcolor"/>**ApplyTrailingIconTintColor**

Gets or sets whether the trailing icon uses the tint color.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The chip's container uses the same AutomationId value.
 - The chip's text label uses the identifier "{AutomationId}_Text".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets the background color for the chip.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.SurfaceContainerLow - Dark = MaterialDarkTheme.SurfaceContainerLow

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets the border color for the chip.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.Outline - Dark = MaterialDarkTheme.Outline

Remarks: This property has no effect if BorderWidth is set to 0.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the border width for the chip, in device-independent units.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 1

Remarks: Set this value to a non-zero value in order to have a visible border.

<br>

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the chip is tapped.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: This property is used to associate a command with an instance of a chip. This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.

- <para>The command runs when the finger is lifted inside the chip, and only when <see cref="M:System.Windows.Input.ICommand.CanExecute(System.Object)">ICommand.CanExecute</see> returns <see langword="true" />.
            Its parameter is <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialChip.CommandParameter">CommandParameter</see> if set; otherwise, the value of <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialChip.IsSelected">IsSelected</see>.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

Remarks: When it is null, the value of IsSelected is passed to the command instead.

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the chip.
 This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: CornerRadius(8)

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the chip.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the font size for the chip.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.LabelLarge / Tablet: 17 - Phone: 14

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the chip is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-isselected"/>**IsSelected**

Gets or sets whether the chip is selected (Filter type only).
 Inherited from IGroupableView.IsSelected.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-leadingicon"/>**LeadingIcon**

Gets or sets a leading icon for the chip.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

<br>

### <a id="properties-leadingiconsize"/>**LeadingIconSize**

Gets or sets the leading icon size.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 18

<br>

### <a id="properties-leadingicontintcolor"/>**LeadingIconTintColor**

Gets or sets the tint color for the chip's leading icon.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.Primary - Dark = MaterialDarkTheme.Primary

<br>

### <a id="properties-padding"/>**Padding**

Gets or sets the padding for the chip.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(16,0)

<br>

### <a id="properties-shadow"/>**Shadow**

Gets or sets the shadow effect cast by the element.
 This is a bindable property.

Property type: [Shadow](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.shadow)<br>

Default value: MaterialElevation.Level1

<br>

### <a id="properties-shadowcolor"/>**ShadowColor**

Gets or sets the shadow color for the chip.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.Shadow - Dark = MaterialDarkTheme.Shadow

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text for the chip.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: [string.Empty](https://docs.microsoft.com/en-us/dotnet/api/system.string.empty)

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the text color for the chip.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.OnSurfaceVariant - Dark = MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the chip is touched.
 Inherited from ITouchableView.TouchAnimation.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets an animation to be executed when the chip is touched.
 Inherited from ITouchableView.TouchAnimationType.
 This is a bindable property.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

Default value: TouchAnimationTypes.Fade

<br>

### <a id="properties-trailingicon"/>**TrailingIcon**

Gets or sets a trailing icon for the chip.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

<br>

### <a id="properties-trailingiconsize"/>**TrailingIconSize**

Gets or sets the trailing icon size.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 18

<br>

### <a id="properties-trailingicontintcolor"/>**TrailingIconTintColor**

Gets or sets the tint color for the chip's trailing icon.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light = MaterialLightTheme.Primary - Dark = MaterialDarkTheme.Primary

<br>

### <a id="properties-type"/>**Type**

Gets or sets the chip type.
 This is a bindable property.

Property type: MaterialChipType<br>

| Name | Value | Description |
| --- | --: | --- |
| Filter | 0 | Filter chips: they can be selected and deselected. |
| Normal | 1 | Assist, input and suggestion chips. |

Default value: MaterialChipType.Normal

Remarks:

- <para>Normal: Help narrow a user’s intent by presenting dynamically generated suggestions, such as possible responses.</para>

- <para>Filter: Use tags or descriptive words to filter content. They can be a good alternative to segmented buttons or checkboxes when viewing a list or search results.</para>

<br>

### <a id="properties-value"/>**Value**

Gets or sets a value for the chip.
 Inherited from IGroupableView.Value.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: MaterialChip.Text

Remarks: If a value is not explicitly set, the control will use the Text property if set or the Id property as its default.

<br>

## Events

### <a id="events-clicked"/>**Clicked**

Occurs once when the chip is tapped, that is, when the finger is lifted inside the chip without scrolling.

Remarks: The sender is the chip and the event arguments are an IsSelectedEventArgs instance with the chip's IsSelected value.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the chip is touched. The sender is the chip.

<br>

## Known issues and pending features

* The Selected property in Appium is not supported when using the AutomationId of this control.
