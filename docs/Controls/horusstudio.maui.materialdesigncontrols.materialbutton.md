# MaterialButton

Buttons react to touch events and follow Material Design Guidelines. [See more](https://m3.material.io/components/buttons/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialButton → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialButton.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialButton
    Type="Elevated"
    Text="Confirm"
    Command="{Binding ButtonCommand}"
    IsBusy="{Binding ButtonCommand.IsRunning}"/>
```

### C# sample

```csharp
var button = new MaterialButton
{
    Type = MaterialButtonType.Filled,
    Text = "Save",
    Command = ButtonCommand,
    IsBusy = ButtonCommand.IsRunning
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/ButtonPage.xaml)

## Properties

### <a id="properties-applyicontintcolor"/>**ApplyIconTintColor**

Gets or sets whether the icon applies the tint color.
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
 - The Button control uses the same AutomationId value.
 - The button's busy indicator uses the identifier "{AutomationId}_BusyIndicator".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-background"/>**Background**

Gets or sets a Brush that describes the background of the button.
 This is a bindable property.

Property type: [Brush](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.brush)<br>

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets a color that describes the background color of the button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets a color that describes the border stroke color of the button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Remarks: This property has no effect if BorderWidth is set to 0.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the width of the border, in device-independent units.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Remarks: Set this value to a non-zero value in order to have a visible border.

<br>

### <a id="properties-busyindicatorcolor"/>**BusyIndicatorColor**

Gets or sets the color for the busy indicator.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-busyindicatorsize"/>**BusyIndicatorSize**

Gets or sets the size for the busy indicator.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 24

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the spacing between each of the characters of Text when displayed on the button.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

<br>

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the button is tapped.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs on the native button click, so it's also triggered from the keyboard and by screen readers. It doesn't run when the touch is cancelled (for example, when a scroll starts on the button or the finger is lifted outside it).

- <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-contentlayout"/>**ContentLayout**

Gets or sets an object that controls the position of the button image and the spacing between the button's image and the button's text.
 This is a bindable property.

Property type: [ButtonContentLayout](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.button.buttoncontentlayout)<br>

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the button, in device-independent units.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 20

<br>

### <a id="properties-custombusyindicator"/>**CustomBusyIndicator**

Gets or sets a custom View for the busy indicator.
 This is a bindable property.

Property type: [View](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.view)<br>

Default value: null

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets a value that indicates whether the font for the text of this button is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

<br>

### <a id="properties-fontautoscalingenabled"/>**FontAutoScalingEnabled**

Gets or sets whether the font of this button scales automatically according to the operating system settings.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

Remarks: Typically this should always be enabled for accessibility reasons.

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the text of this button.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Medium

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the size of the font for the text of this button.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.LabelLarge / Tablet: 17 - Phone: 14

<br>

### <a id="properties-heightrequest"/>**HeightRequest**

Gets or sets the desired height override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 40

Remarks: HeightRequest does not immediately change the Bounds of an element; setting the HeightRequest will change the resulting height of the element during the next layout pass.

<br>

### <a id="properties-iconsize"/>**IconSize**

Gets or sets the icon size.
 This is a bindable property.

Property type: [Size](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.size)<br>

Default value: Size.Zero

Remarks: With the default value of Size.Zero, the icon size is handled by each platform's native behavior. If a size is specified, that size is applied to the icon on all platforms.

<br>

### <a id="properties-icontintcolor"/>**IconTintColor**

Gets or sets the color for the icon of the button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

<br>

### <a id="properties-imagesource"/>**ImageSource**

Gets or sets the image (icon) displayed on the button, next to the text.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: Use ContentLayout to set the position of the image.

<br>

### <a id="properties-internalbutton"/>**InternalButton**

Internal implementation of the Button control.

Property type: [Button](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.button)<br>

Remarks: This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.

<br>

### <a id="properties-internalicontintcolor"/>**InternalIconTintColor**

This property is for internal use by the control. The IconTintColor property should be used instead.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

<br>

### <a id="properties-isbusy"/>**IsBusy**

Gets or sets whether the button is in a busy state (for example, while its Command is running).
 When busy, the button is replaced by the busy indicator.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-linebreakmode"/>**LineBreakMode**

Gets or sets how Text is shown when it doesn't fit in the button.
 This is a bindable property.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

<br>

### <a id="properties-padding"/>**Padding**

Gets or sets the padding for the button.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(24, 0)

Remarks: While the default value is kept, the padding is adjusted automatically when the button shows an ImageSource.

<br>

### <a id="properties-shadow"/>**Shadow**

Gets or sets the shadow effect cast by the element.
 This is a bindable property.

Property type: [Shadow](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.shadow)<br>

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text displayed as the content of the button.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

Remarks: Changing the text of a button will trigger a layout cycle.

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text of the button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnPrimary - Dark: MaterialDarkTheme.OnPrimary

<br>

### <a id="properties-textdecorations"/>**TextDecorations**

Gets or sets decorations for the button text.
 This is a bindable property.

Property type: [TextDecorations](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.textdecorations)<br>

Default value: TextDecorations.None

<br>

### <a id="properties-texttransform"/>**TextTransform**

Applies text transformation to the Text displayed on this button.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the button is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when the button is touched.
 The animation runs when the button is pressed and reverts when it's released.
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

Gets or sets the button type according to MaterialButtonType.
 This is a bindable property.

Property type: MaterialButtonType<br>

| Name | Value | Description |
| --- | --: | --- |
| Elevated | 0 | Elevated button. |
| Filled | 1 | Filled button. |
| Tonal | 2 | Filled tonal button. |
| Outlined | 3 | Outlined button. |
| Text | 4 | Text button. |
| Custom | 5 | Custom button. |

Default value: MaterialButtonType.Filled

<br>

## Events

### <a id="events-clicked"/>**Clicked**

Occurs when the button is clicked: tapped, or activated from the keyboard or by an accessibility action.
 It's raised after Command runs, and it isn't raised when the touch is cancelled (scroll, finger lifted outside the button).

<br>

### <a id="events-focused"/>**Focused**

Occurs when the button is focused.

<br>

### <a id="events-pressed"/>**Pressed**

Occurs when the button is pressed.

<br>

### <a id="events-released"/>**Released**

Occurs when the touch on the button ends, including when it's cancelled (scroll, finger lifted outside the button).
 Use Clicked or Command to react only to completed taps.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the button is touched: pressed or released.
 As with Released, a release is also reported when the touch is cancelled.

<br>

### <a id="events-unfocused"/>**Unfocused**

Occurs when the button is unfocused.

<br>

## Known issues and pending features

* [iOS] IconTintColor doesn't react to VisualStateManager changes.
 * Shadow doesn't react to VisualStateManager changes.
 * ContentLayout is buggy.
 * Add default Material behavior for pressed state on default styles (v2).
 * [iOS] FontAttributes doesn't work (MAUI issue).
