# TouchEventArgs

Provides data for the ITouchableView.Touch event.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: TouchEventArgs → [EventArgs](https://learn.microsoft.com/en-us/dotnet/api/system.eventargs)

<br>

## Properties

### <a id="properties-toucheventtype"/>**TouchEventType**

Gets the type of the touch event.

Property type: TouchEventType<br>

| Name | Value | Description |
| --- | --: | --- |
| Pressed | 0 | Pressed: The touch started on the view. |
| Released | 1 | Released: The finger was lifted inside the view without scrolling (a tap). |
| Cancelled | 2 | Cancelled: The finger was lifted outside the view, or the system cancelled the touch. |
| Ignored | 3 | Ignored: The touch became a scroll, a drag or a multi-touch gesture. |

<br>
