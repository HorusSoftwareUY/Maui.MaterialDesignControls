# MaterialIconButton

Icon buttons react to touch events and follow Material Design Guidelines. [See more](https://m3.material.io/components/icon-buttons/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialIconButton → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialIconButton.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialIconButton
        Type="Standard"
        ImageSource="settings.png"
        Command="{Binding MaterialIconButton4Command}"
        CommandParameter="Standard icon button clicked!"
        IsBusy="{Binding MaterialIconButton4Command.IsRunning}"/>
```

### C# sample

```csharp
var iconButton = new MaterialIconButton()
{
    Type = MaterialIconButtonType.Standard,
    ImageSource = "Standard.png"
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/IconButtonPage.xaml)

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
 - The Image control uses the same AutomationId value.
 - The icon button's busy indicator uses the identifier "{AutomationId}_BusyIndicator".
 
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

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the icon button is tapped.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs when the finger is lifted inside the icon button without scrolling. It doesn't run when the touch is cancelled.

- <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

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

### <a id="properties-heightrequest"/>**HeightRequest**

Gets or sets the desired height override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 40

Remarks: HeightRequest does not immediately change the Bounds of an element; setting the HeightRequest will change the resulting height of the element during the next layout pass.

<br>

### <a id="properties-icontintcolor"/>**IconTintColor**

Gets or sets the color for the icon of the button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

<br>

### <a id="properties-imagesource"/>**ImageSource**

Gets or sets the icon displayed on the button.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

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

### <a id="properties-padding"/>**Padding**

Gets or sets the padding for the button.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(8)

<br>

### <a id="properties-shadow"/>**Shadow**

Gets or sets the shadow effect cast by the element.
 This is a bindable property.

Property type: [Shadow](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.shadow)<br>

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the icon button is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when the icon button is touched.
 The animation runs when the icon button is pressed and reverts when it's released.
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

Gets or sets the button type.
 This is a bindable property.

Property type: MaterialIconButtonType<br>

| Name | Value | Description |
| --- | --: | --- |
| Filled | 0 | Filled icon button. |
| Tonal | 1 | Filled tonal icon button. |
| Outlined | 2 | Outlined icon button. |
| Standard | 3 | Standard icon button. |
| Custom | 4 | Custom icon button. |

Default value: MaterialIconButtonType.Standard

<br>

### <a id="properties-widthrequest"/>**WidthRequest**

Gets or sets the desired width override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 40

Remarks: WidthRequest does not immediately change the Bounds of an element; setting the WidthRequest will change the resulting width of the element during the next layout pass.

<br>

## Events

### <a id="events-clicked"/>**Clicked**

Occurs when the icon button is tapped: the finger is lifted inside the icon button without scrolling.
 It's raised after Command runs, together with Released.

<br>

### <a id="events-pressed"/>**Pressed**

Occurs when the icon button is pressed.

<br>

### <a id="events-released"/>**Released**

Occurs when the icon button is released: the finger is lifted inside the icon button without scrolling.
 It's raised after Command runs, together with Clicked. A cancelled touch doesn't raise it.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the icon button is touched: pressed, released, cancelled or ignored.

<br>

## Known issues and pending features

* Shadow doesn't react to VisualStateManager changes.
 * Add default Material behavior for pressed state on default styles (v2).
