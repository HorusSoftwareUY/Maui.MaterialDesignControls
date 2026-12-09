# MaterialViewButton

View buttons wrap any View so it reacts to touch events like a button.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialViewButton → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

## Properties

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the view button is tapped.
 The command runs only when ICommand.CanExecute returns true; it doesn't change IsEnabled.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs when the finger is lifted inside the view button without scrolling. It doesn't run when the touch is cancelled.

- <para>The view button reacts to touches only when this command or a touch event handler (<see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialViewButton.Clicked">Clicked</see>, <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialViewButton.Pressed">Pressed</see>, <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialViewButton.Released">Released</see> or <see cref="E:HorusStudio.Maui.MaterialDesignControls.MaterialViewButton.Touch">Touch</see>) is set.</para>

- <para>This property is most often set in the MVVM pattern to bind callbacks back into the ViewModel.</para>

<br>

### <a id="properties-commandparameter"/>**CommandParameter**

Gets or sets the parameter to pass to the Command property.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the view button is touched.
 When set, it overrides TouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation to be executed when the view button is touched.
 The animation runs when the view button is pressed and reverts when it's released.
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

## Events

### <a id="events-clicked"/>**Clicked**

Occurs when the view button is tapped: the finger is lifted inside the view button without scrolling.
 It's raised after Command runs, together with Released.

<br>

### <a id="events-pressed"/>**Pressed**

Occurs when the view button is pressed.

<br>

### <a id="events-released"/>**Released**

Occurs when the view button is released: the finger is lifted inside the view button without scrolling.
 It's raised after Command runs, together with Clicked. A cancelled touch doesn't raise it.

<br>

### <a id="events-touch"/>**Touch**

Occurs when the view button is touched: pressed, released, cancelled or ignored.

<br>
