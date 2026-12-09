# MaterialCheckBox

Checkboxes let users select one or more items from a list, or turn an item on or off, and follow Material Design Guidelines. [See more](https://m3.material.io/components/checkbox/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialCheckBox → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialCheckBox.jpg)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialCheckBox
        TextSide="Left"
        CheckedChangedCommand="{Binding CheckedChangedCommand}"
        Text="Checkbox 1"/>
```

### C# sample

```csharp
var checkBox = new MaterialCheckBox()
{
    Text = "Checkbox 1",
    TextSide = TextSide.Left,
    CheckedChangedCommand = viewModel.CheckedChangedCommand
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/CheckboxPage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The internal CheckBox control uses the same AutomationId value.
 - The checkbox's text label uses the identifier "{AutomationId}_Text".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the spacing between characters of the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyLarge

<br>

### <a id="properties-checkedchangedcommand"/>**CheckedChangedCommand**

Gets or sets the command to invoke when the IsChecked value changes.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: This property is used to associate a command with an instance of a checkbox.
 This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.
 The command runs whenever IsChecked changes, including when it is set in code, and only when ICommand.CanExecute returns true.
 The command parameter is of type [bool](https://learn.microsoft.com/en-us/dotnet/api/system.boolean) and corresponds to the value of the IsChecked property.

<br>

### <a id="properties-color"/>**Color**

Gets or sets the color for the checkbox.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-content"/>**Content**

Gets the content of the checkbox.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This property is read-only because the content is built internally from the checkbox and its label. Use Text instead.

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets the text style of the label.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-fontautoscalingenabled"/>**FontAutoScalingEnabled**

Gets or sets whether the label reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the font size of the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge / Tablet: 19 - Phone: 16

<br>

### <a id="properties-internalcheckbox"/>**InternalCheckBox**

Internal implementation of the CheckBox control.

Property type: [CheckBox](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.checkbox)<br>

Remarks: This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.

<br>

### <a id="properties-ischecked"/>**IsChecked**

Gets or sets whether the checkbox is checked.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the checkbox is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text for the checkbox.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-textside"/>**TextSide**

Gets or sets the side of the checkbox where the label is displayed.
 This is a bindable property.

Property type: TextSide<br>

| Name | Value | Description |
| --- | --: | --- |
| Right | 0 | Right: The text is placed on the right of the content. |
| Left | 1 | Left: The text is placed on the left of the content. |

Default value: TextSide.Right

<br>

### <a id="properties-texttransform"/>**TextTransform**

Gets or sets the casing of the label.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-tickcolor"/>**TickColor**

Gets or sets the color for the tick.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.OnPrimary - Dark: MaterialDarkTheme.OnPrimary

Remarks: Only supported on iOS and Mac Catalyst.

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the checkbox is touched.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets an animation to be executed when the checkbox is touched.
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

## Events

### <a id="events-checkedchanged"/>**CheckedChanged**

Occurs when the IsChecked value changes, including when it is set in code.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the checkbox is touched, while it is enabled.

<br>

## Known issues and pending features

* [iOS] FontAttributes doesn't work.
 * The Selected property in Appium is not supported when using the AutomationId of this control, just like with the native MAUI control.
