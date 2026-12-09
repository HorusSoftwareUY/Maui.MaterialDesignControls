# MaterialFloatingButton

Floating action buttons (FABs) help people take primary actions and follow Material Design Guidelines. [See more](https://m3.material.io/components/floating-action-button/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialFloatingButton → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialFloatingButton.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialFloatingButton
      Icon="IconButton"
      Command="{Binding FloatingButtonActionCommand}"
      x:Name="MaterialFloatingButton"/>
```

### C# sample

```csharp
var floatingButton = new MaterialFloatingButton()
{
    Icon = "IconButton",
    Command = ActionCommand
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/FloatingButtonPage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 Note: On Android, the value assigned to this AutomationId property
 will be mapped to the native Android property ContentDescription (content-desc),
 unlike most other controls where it maps to the Id (resource-id) property.

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets the background color of the floating button.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.PrimaryContainer - Dark: MaterialDarkTheme.PrimaryContainer

<br>

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the floating button is tapped.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs on the native tap, so it's also triggered by accessibility actions (TalkBack, VoiceOver).

- <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius of the floating button.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 16

Remarks: Changing Type sets this property to the corner radius of that type.

<br>

### <a id="properties-heightrequest"/>**HeightRequest**

Gets or sets the desired height override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: -1

Remarks:

- <para>The default value of -1 means the value is unset; the effective minimum height will be zero.</para>

- <para>
  <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialFloatingButton.HeightRequest">HeightRequest</see> does not immediately change the Bounds of an element; setting the <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialFloatingButton.HeightRequest">HeightRequest</see> will change the resulting height of the element during the next layout pass.</para>

<br>

### <a id="properties-icon"/>**Icon**

Gets or sets the icon of the floating button.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: An empty ImageSource (no icon)

<br>

### <a id="properties-iconcolor"/>**IconColor**

Gets or sets the color of the floating button icon.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnPrimaryContainer - Dark: MaterialDarkTheme.OnPrimaryContainer

<br>

### <a id="properties-iconsize"/>**IconSize**

Gets or sets the size of the floating button icon.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 24

Remarks: Changing Type sets this property to the size of that type.

<br>

### <a id="properties-margin"/>**Margin**

Gets or sets the margin between the floating button and the edges of the screen.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(16)

<br>

### <a id="properties-padding"/>**Padding**

Gets or sets the padding between the floating button border and its icon.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(16)

Remarks: Changing Type sets this property to the padding of that type.

<br>

### <a id="properties-position"/>**Position**

Gets or sets the screen corner where the floating button is placed.
 This is a bindable property.

Property type: MaterialFloatingButtonPosition<br>

| Name | Value | Description |
| --- | --: | --- |
| TopLeft | 0 | Top left corner. |
| TopRight | 1 | Top right corner. |
| BottomLeft | 2 | Bottom left corner. |
| BottomRight | 3 | Bottom right corner. |

Default value: MaterialFloatingButtonPosition.BottomRight

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the floating button is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when the floating button is touched.
 The animation runs when the floating button is pressed and reverts when it's released.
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

Gets or sets the floating button type.
 This is a bindable property.

Property type: MaterialFloatingButtonType<br>

| Name | Value | Description |
| --- | --: | --- |
| FAB | 0 | Default FAB, used to represent the screen’s primary action. |
| Small | 1 | Small FAB, used for a secondary, supporting action, or in place of a default FAB in compact window sizes. |
| Large | 2 | Large FAB, useful when the layout calls for a clear and prominent primary action, and where a larger footprint would help the user engage. |

Default value: MaterialFloatingButtonType.FAB

Remarks: Changing the type sets IconSize, CornerRadius and Padding to the values of that type:
 FAB: 24, 16 and 16; Small: 24, 12 and 8; Large: 36, 28 and 30.

<br>

### <a id="properties-widthrequest"/>**WidthRequest**

Gets or sets the desired width override of this element.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: -1

Remarks:

- <para>The default value of -1 means the value is unset; the effective minimum width will be zero.</para>

- <para>
  <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialFloatingButton.WidthRequest">WidthRequest</see> does not immediately change the Bounds of an element; setting the <see cref="P:HorusStudio.Maui.MaterialDesignControls.MaterialFloatingButton.WidthRequest">WidthRequest</see> will change the resulting width of the element during the next layout pass.</para>

<br>

## Events

### <a id="events-touch"/>**Touch**

Occurs when the floating button is touched: pressed, released, cancelled or ignored.

<br>

## Known issues and pending features

* [Android] Only one floating button can be visible per page.
