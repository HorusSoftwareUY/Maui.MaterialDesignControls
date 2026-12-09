# ITouchableView

The ITouchableView interface serves as a base for touchable views.

Namespace: HorusStudio.Maui.MaterialDesignControls

<br>

## Properties

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the view is enabled. The press animation only runs when the view is enabled.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when the view is pressed. It is reverted when the touch ends. When set, it takes precedence over TouchAnimationType.

Property type: ITouchAnimation<br>

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the animation type to be executed when the view is pressed. It is reverted when the touch ends.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

<br>

## Events

### <a id="events-touch"/>**Touch**

Raised for each touch event on the view (pressed, released, cancelled or ignored).

<br>
