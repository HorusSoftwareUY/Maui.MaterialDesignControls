# MaterialCard

Cards display content and actions about a single subject, and follow Material Design Guidelines. [See more](https://m3.material.io/components/cards/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialCard → [Border](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.border)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialCard.jpg)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialCard
    Type="Elevated">
    <VerticalStackLayout
        Spacing="8">
        <material:MaterialLabel
            Type="TitleMedium"
            Text="Elevated type"/>
        <material:MaterialLabel
            Text="Elevated cards provide separation from a patterned background."/>
    </VerticalStackLayout>
</material:MaterialCard>
```

### C# sample

```csharp
var label = new MaterialLabel()
{
    Text = "This is a card."
};

var vStack = new VerticalStackLayout()
{
    label
};
    
var card = new MaterialCard()
{
    Type = MaterialCardType.Elevated,
    Content = vStack
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/CardPage.xaml)

## Properties

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets a color that describes the background color of the card.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.SurfaceContainerHighest - Dark: MaterialDarkTheme.SurfaceContainerHighest

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets a color that describes the border stroke color of the card.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Remarks: This property has no effect if BorderWidth is set to 0.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the width of the border, in device-independent units.
 This is a bindable property.

Property type: [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

Remarks: Set this value to a non-zero value in order to have a visible border.

<br>

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the card is tapped.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs when the finger is lifted inside the card without scrolling. It doesn't run when the touch is cancelled.

- <para>The card reacts to touches only when this command or a touch event handler (<see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialCard.Clicked">Clicked</see>, <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialCard.Pressed">Pressed</see>, <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialCard.Released">Released</see> or <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialCard.Touch">Touch</see>) is set.</para>

- <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the card, in device-independent units.
 This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: CornerRadius(12)

<br>

### <a id="properties-shadow"/>**Shadow**

Gets or sets the shadow effect cast by the element.
 This is a bindable property.

Property type: [Shadow](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.shadow)<br>

<br>

### <a id="properties-shadowcolor"/>**ShadowColor**

Gets or sets a color that describes the shadow color of the card.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Remarks: This property only has an effect when the card has a shadow, for example with the Elevated type or when Shadow is set.

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the card is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when the card is touched.
 The animation runs when the card is pressed and reverts when it's released.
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

Gets or sets the card type.
 This is a bindable property.

Property type: MaterialCardType<br>

| Name | Value | Description |
| --- | --: | --- |
| Elevated | 0 | Elevated card. |
| Filled | 1 | Filled card. |
| Outlined | 2 | Outlined card. |
| Custom | 3 | Custom card. |

Default value: MaterialCardType.Filled

<br>

## Events

### <a id="events-clicked"/>**Clicked**

Occurs when the card is tapped: the finger is lifted inside the card without scrolling.
 It's raised after Command runs, together with Released.

<br>

### <a id="events-pressed"/>**Pressed**

Occurs when the card is pressed.

<br>

### <a id="events-released"/>**Released**

Occurs when the card is released: the finger is lifted inside the card without scrolling.
 It's raised after Command runs, together with Clicked. A cancelled touch doesn't raise it.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the card is touched: pressed, released, cancelled or ignored.

<br>

## Known issues and pending features

* Disabled-state colors look a bit off with the opacities the guidelines specify; they need to be reviewed.
