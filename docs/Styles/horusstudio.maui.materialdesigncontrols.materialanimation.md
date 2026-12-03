# MaterialAnimation

MaterialAnimation allows for configuring animations used in the interactions and visual reactions of controls, enhancing the smoothness and appeal of the user interface.

Namespace: HorusStudio.Maui.MaterialDesignControls

<br>

## Properties

### <a id="properties-erroranimationtype"/>**ErrorAnimationType**

Gets or sets the default animation that validable controls run when they have an error.

Property type: ErrorAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Shake | 1 | Shake: Represents an animation that simulates a "shake" effect by moving the target element back and forth along the X-axis. It runs for 1500 ms. |
| Heart | 2 | Heart: Represents an animation that performs a "heartbeat" effect by scaling the target element in a pulsating manner. It runs for 1200 ms. |
| Jump | 3 | Jump: Represents an animation that creates a "jump" effect by translating the target element along the Y-axis. It runs for 1200 ms. |

Default value: ErrorAnimationTypes.None

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets the default animation that touchable controls run when they are pressed.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

Default value: TouchAnimationTypes.Fade

<br>
