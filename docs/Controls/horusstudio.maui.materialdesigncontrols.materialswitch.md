# MaterialSwitch

Switches toggle the selection of an item on or off, and follow Material Design Guidelines. [See more](https://m3.material.io/components/switch/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialSwitch → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSwitch.jpg)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialSwitch
        IsToggled="True"/>
```

### C# sample

```csharp
var materialSwitch = new MaterialSwitch()
{
    IsToggled = true
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SwitchPage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The switch (track and thumb) uses the same AutomationId value.
 - The switch's text label uses the identifier "{AutomationId}_Text".
 - The supporting text label uses the identifier "{AutomationId}_SupportingText".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets a color that describes the border stroke color of the switch.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.Outline - Dark: MaterialDarkTheme.Outline

Remarks: This property has no effect if BorderWidth is set to 0. The default style changes this color with the visual state.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the width of the border.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 2

Remarks: Set this value to a non-zero value in order to have a visible border.

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets a value that indicates whether the font for the text of this switch is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the text of this switch.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the size of the font for the text of this switch.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge / Tablet: 19 - Phone: 16

<br>

### <a id="properties-horizontaltextalignment"/>**HorizontalTextAlignment**

Gets or sets a value that indicates the horizontal alignment of the text and supporting text.
 This is a bindable property.

Property type: [TextAlignment](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.textalignment)<br>

Default value: TextAlignment.Start

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the switch is enabled.
 When it is false, the switch shows the OnDisabled or OffDisabled visual state.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-istoggled"/>**IsToggled**

Gets or sets whether the switch is on.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

Remarks: The value changes as soon as the toggle starts, before the thumb animation ends.

<br>

### <a id="properties-selectedicon"/>**SelectedIcon**

Gets or sets an image to display on the switch's thumb when it is in the On state.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

<br>

### <a id="properties-spacing"/>**Spacing**

Gets or sets the spacing between the switch and its texts (Text and SupportingText).
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 16

<br>

### <a id="properties-supportingfontattributes"/>**SupportingFontAttributes**

Gets or sets a value that indicates whether the font for the supporting text of this switch is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-supportingfontfamily"/>**SupportingFontFamily**

Gets or sets the font family for the supporting text of this switch.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-supportingfontsize"/>**SupportingFontSize**

Gets or sets the size of the font for the supporting text of this switch.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodySmall / Tablet: 15 - Phone: 12

<br>

### <a id="properties-supportingtext"/>**SupportingText**

Gets or sets the supporting text displayed next to the switch and under the text.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-supportingtextcolor"/>**SupportingTextColor**

Gets or sets the color for the supporting text of the switch.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text displayed next to the switch.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text of the switch.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.OnSurface - Dark: MaterialDarkTheme.OnSurface

<br>

### <a id="properties-textside"/>**TextSide**

Gets or sets whether the text and supporting text are displayed to the left or right of the switch.
 This is a bindable property.

Property type: TextSide<br>

| Name | Value | Description |
| --- | --: | --- |
| Right | 0 | Right: The text is placed on the right of the content. |
| Left | 1 | Left: The text is placed on the left of the content. |

Default value: TextSide.Left

<br>

### <a id="properties-textspacing"/>**TextSpacing**

Gets or sets the spacing between the Text and the SupportingText.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 4

<br>

### <a id="properties-thumbcolor"/>**ThumbColor**

Gets or sets a color that describes the thumb color of the switch.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.Outline - Dark: MaterialDarkTheme.Outline

Remarks: The default style changes this color with the visual state: the On state uses OnPrimary.

<br>

### <a id="properties-toggledcommand"/>**ToggledCommand**

Gets or sets the command to invoke when the user toggles the switch.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: This property is used to associate a command with an instance of a switch.
 This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.
 The command runs only when the user taps the switch (not when IsToggled is set in code), and only when ICommand.CanExecute returns true.
 The command parameter is of type [bool](https://learn.microsoft.com/en-us/dotnet/api/system.boolean) and corresponds to the new value of the IsToggled property.

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the switch is touched.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets an animation to be executed when the switch is touched.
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

### <a id="properties-trackcolor"/>**TrackColor**

Gets or sets a color that describes the track color of the switch.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.SurfaceContainerHighest - Dark: MaterialDarkTheme.SurfaceContainerHighest

Remarks: The default style changes this color with the visual state: the On state uses Primary.

<br>

### <a id="properties-trackheightrequest"/>**TrackHeightRequest**

Gets or sets the desired height of the track.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: iOS / Mac Catalyst: 32 - Android: 36

Remarks: The default value is also the minimum value: smaller values are ignored.

<br>

### <a id="properties-trackwidthrequest"/>**TrackWidthRequest**

Gets or sets the desired width of the track.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: iOS / Mac Catalyst: 52 - Android: 56

Remarks: The default value is also the minimum value: smaller values are ignored.

<br>

### <a id="properties-unselectedicon"/>**UnselectedIcon**

Gets or sets an image to display on the switch's thumb when it is in the Off state.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: When it is null, the thumb is drawn smaller in the Off state.

<br>

## Events

### <a id="events-toggled"/>**Toggled**

Occurs when the user toggles the switch by tapping it.

Remarks: It is not raised when IsToggled is set in code.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the switch is touched, while it is enabled.

<br>

## Known issues and pending features

* Track color animation: change from on-track color to off-track color within the toggle animation.
 * [iOS] FontAttributes and SupportingFontAttributes don't work (MAUI issue)
 * The Selected property in Appium is not supported when using the AutomationId of this control, just like with the native MAUI control.
