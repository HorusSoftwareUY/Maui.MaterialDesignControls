# IValidableView

The IValidableView interface serves as a base for validable views.

Namespace: HorusStudio.Maui.MaterialDesignControls

<br>

## Properties

### <a id="properties-erroranimation"/>**ErrorAnimation**

Gets or sets a custom animation to be executed when the control has an error. When set, it takes precedence over ErrorAnimationType.

Property type: IErrorAnimation<br>

<br>

### <a id="properties-erroranimationtype"/>**ErrorAnimationType**

Gets or sets the animation type to be executed when the control has an error.

Property type: ErrorAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Shake | 1 | Shake: Represents an animation that simulates a "shake" effect by moving the target element back and forth along the X-axis. It runs for 1500 ms. |
| Heart | 2 | Heart: Represents an animation that performs a "heartbeat" effect by scaling the target element in a pulsating manner. It runs for 1200 ms. |
| Jump | 3 | Jump: Represents an animation that creates a "jump" effect by translating the target element along the Y-axis. It runs for 1200 ms. |

<br>
