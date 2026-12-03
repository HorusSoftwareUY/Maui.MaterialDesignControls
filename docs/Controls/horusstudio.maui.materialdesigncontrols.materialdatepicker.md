# MaterialDatePicker

Date Pickers let users select a date. They typically appear in forms and dialogs and, partially, follow Material Design Guidelines. [See more](https://m3.material.io/components/date-pickers/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialDatePicker → MaterialInputBase

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialDatePicker.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialDatePicker
    Placeholder="Creation date" />
```

### C# sample

```csharp
var datePicker = new MaterialDatePicker
{
    Placeholder = "Creation date"
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/DatePickerPage.xaml)

## Properties

### <a id="properties-alwaysshowlabel"/>**AlwaysShowLabel**

Gets or sets whether the label is always displayed.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

<br>

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The main input control (e.g., Entry, Editor, Picker, etc.) uses the same AutomationId value.
 - The hint label uses the identifier "{AutomationId}_Hint".
 - The supporting text label uses the identifier "{AutomationId}_SupportingText".
 - The placeholder text label uses the identifier "{AutomationId}_Placeholder".
 - The leading icon button uses the identifier "{AutomationId}_LeadingIcon".
 - The trailing icon button uses the identifier "{AutomationId}_TrailingIcon".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-background"/>**Background**

Gets or sets a Brush that describes the background of the input. This is a bindable property.

Property type: [Brush](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.brush)<br>

Default value: null

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets a color that describes the background color of the input. This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: null. When not set, the color depends on Type. Filled: Light: MaterialLightTheme.SurfaceContainerHighest - Dark: MaterialDarkTheme.SurfaceContainerHighest. Outlined: Light: MaterialLightTheme.Surface - Dark: MaterialDarkTheme.Surface

<br>

### <a id="properties-bordercolor"/>**BorderColor**

Gets or sets a color that describes the border stroke color of the input. This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

Remarks: This property has no effect if BorderWidth is set to 0.

<br>

### <a id="properties-borderwidth"/>**BorderWidth**

Gets or sets the width of the border, in device-independent units. This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 1

Remarks: Set this value to a non-zero value in order to have a visible border. While it keeps its default value, the border width follows the Material Design specification for the current state (2 when focused).

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the number of device-independent units between characters of the text displayed by the date picker.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyLarge: 0.5

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the input, in device-independent units. This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: Filled: CornerRadius(4,4,0,0) - Outlined: CornerRadius(4)

Remarks: When Type is MaterialInputType.Filled, only the top corners of the value are used: the bottom corners are always 0.

<br>

### <a id="properties-date"/>**Date**

Gets or sets the selected date.
 This is a bindable property.

Property type: [Nullable&lt;DateTime&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1)<br>

Default value: null

Remarks: If the picker loses focus while no date is set, the date shown by the native picker is assigned.

<br>

### <a id="properties-dateselectedcommand"/>**DateSelectedCommand**

Gets or sets the command to invoke when the selected date changes. This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command is executed with a null parameter. It isn't executed when a new MinimumDate or MaximumDate moves the date into the range.

<br>

### <a id="properties-erroranimation"/>**ErrorAnimation**

Gets or sets a custom animation to be executed when the control has an error.
 This is a bindable property.

Property type: IErrorAnimation<br>

Default value: null

Remarks: When this property is set, the ErrorAnimationType property is ignored.

<br>

### <a id="properties-erroranimationtype"/>**ErrorAnimationType**

Gets or sets the animation type to be executed when the control has an error.
 This is a bindable property.

Property type: ErrorAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Shake | 1 | Shake: Represents an animation that simulates a "shake" effect by moving the target element back and forth along the X-axis. It runs for 1500 ms. |
| Heart | 2 | Heart: Represents an animation that performs a "heartbeat" effect by scaling the target element in a pulsating manner. It runs for 1200 ms. |
| Jump | 3 | Jump: Represents an animation that creates a "jump" effect by translating the target element along the Y-axis. It runs for 1200 ms. |

Default value: MaterialAnimation.ErrorAnimationType: ErrorAnimationTypes.None

Remarks: This property will only be considered if the ErrorAnimation property is null.

<br>

### <a id="properties-erroricon"/>**ErrorIcon**

Gets or sets the trailing icon displayed when the input has an error. This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: MaterialIcon.Error

Remarks: For more options see MaterialIconButton.

<br>

### <a id="properties-focusedcommand"/>**FocusedCommand**

Gets or sets the command to invoke when the input gains focus. This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command is executed with a null parameter.

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets a value that indicates whether the font for the text of this input is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-fontautoscalingenabled"/>**FontAutoScalingEnabled**

Gets or sets whether the font of this date picker scales automatically according
 to the operating system settings.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: True

Remarks: Typically this should always be enabled for accessibility reasons.

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the text of the input.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the font size for the text of the input.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge: Tablet = 19 / Phone = 16

<br>

### <a id="properties-format"/>**Format**

Gets or sets the format of the date displayed to the user.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFormat.DateFormat: yyyy/MM/dd

Remarks: The format string is passed to `DateTime.ToString(string)`.

<br>

### <a id="properties-haserror"/>**HasError**

Gets or sets whether the input has an error. This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

<br>

### <a id="properties-heightrequest"/>**HeightRequest**

Gets or sets the desired height of the input. This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 48

<br>

### <a id="properties-horizontaltextalignment"/>**HorizontalTextAlignment**

Gets or sets the horizontal text alignment for the input.
 This is a bindable property.

Property type: [TextAlignment](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.textalignment)<br>

Default value: TextAlignment.Start

<br>

### <a id="properties-inputtapcommand"/>**InputTapCommand**

Gets or sets the command to invoke when the input is tapped.

Property type: ICommand<br>

Default value: A command that focuses the input.

Remarks: This property is used internally, and it's recommended to avoid setting it directly.

<br>

### <a id="properties-internalborderwidth"/>**InternalBorderWidth**

This property is for internal use by the control. BorderWidth property should be used instead.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

<br>

### <a id="properties-internaldatepicker"/>**InternalDatePicker**

Internal implementation of the DatePicker control.

Property type: [DatePicker](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.datepicker)<br>

Remarks: This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the input is enabled. This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: True

<br>

### <a id="properties-isfocused"/>**IsFocused**

Gets or sets whether the input has focus. This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

Remarks: This value is updated by the control when the inner input gains or loses focus.

<br>

### <a id="properties-label"/>**Label**

Gets or sets the text displayed as the label of the input.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-labelcolor"/>**LabelColor**

Gets or sets the text color for the label.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-labelfontfamily"/>**LabelFontFamily**

Gets or sets the font family for the label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-labellinebreakmode"/>**LabelLineBreakMode**

Gets or sets the line break mode for the label. This is a bindable property.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.NoWrap

<br>

### <a id="properties-labelmargin"/>**LabelMargin**

Gets or sets the margin for the label.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Filled: Thickness(0). Outlined: Thickness(12,0,0,0)

Remarks: While it isn't set, the value follows Type. Once you set it, your value is kept when the type, focus or error state changes.

<br>

### <a id="properties-labelpadding"/>**LabelPadding**

Gets or sets the padding for the label.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Filled: Thickness(0). Outlined: Thickness(4,1)

Remarks: While it isn't set, the value follows Type. Once you set it, your value is kept when the type, focus or error state changes.

<br>

### <a id="properties-labelsize"/>**LabelSize**

Gets or sets the font size for the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodySmall: Tablet = 15 / Phone = 12

<br>

### <a id="properties-leadingicon"/>**LeadingIcon**

Gets or sets a leading icon (bitmap image) displayed on the input. This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: For more options see MaterialIconButton.

<br>

### <a id="properties-leadingiconcommand"/>**LeadingIconCommand**

Gets or sets the command to invoke when the leading icon is tapped. This is a bindable property.

Property type: ICommand<br>

Default value: A command that focuses the input.

<br>

### <a id="properties-leadingiconcommandparameter"/>**LeadingIconCommandParameter**

Gets or sets the parameter to pass to LeadingIconCommand. This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-leadingicontintcolor"/>**LeadingIconTintColor**

Gets or sets the color for the leading icon of the input.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-maximumdate"/>**MaximumDate**

Gets or sets the maximum selectable date.
 This is a bindable property.

Property type: [DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime)<br>

Default value: [DateTime.MaxValue](https://docs.microsoft.com/en-us/dotnet/api/system.datetime.maxvalue)

<br>

### <a id="properties-minimumdate"/>**MinimumDate**

Gets or sets the minimum selectable date.
 This is a bindable property.

Property type: [DateTime](https://learn.microsoft.com/en-us/dotnet/api/system.datetime)<br>

Default value: [DateTime.MinValue](https://docs.microsoft.com/en-us/dotnet/api/system.datetime.minvalue)

<br>

### <a id="properties-placeholder"/>**Placeholder**

Gets or sets the text displayed as the placeholder of the input.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

Remarks: If Label is empty, setting the placeholder also sets the label to the same text.

<br>

### <a id="properties-placeholdercolor"/>**PlaceholderColor**

Gets or sets the text color for the placeholder.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-placeholderfontfamily"/>**PlaceholderFontFamily**

Gets or sets the font family for the placeholder.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-placeholderlinebreakmode"/>**PlaceholderLineBreakMode**

Gets or sets the line break mode for the placeholder.
 This is a bindable property.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.NoWrap

<br>

### <a id="properties-placeholdersize"/>**PlaceholderSize**

Gets or sets the font size for the placeholder.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge: Tablet = 19 / Phone = 16

<br>

### <a id="properties-supportingcolor"/>**SupportingColor**

Gets or sets the text color for the supporting text. This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-supportingfontfamily"/>**SupportingFontFamily**

Gets or sets the font family for the supporting text. This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-supportinglinebreakmode"/>**SupportingLineBreakMode**

Gets or sets the line break mode for the supporting text. This is a bindable property.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.NoWrap

<br>

### <a id="properties-supportingmargin"/>**SupportingMargin**

Gets or sets the margin for the supporting text. This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(16, 4)

<br>

### <a id="properties-supportingsize"/>**SupportingSize**

Gets or sets the font size for the supporting text. This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodySmall: Tablet = 15 / Phone = 12

<br>

### <a id="properties-supportingtext"/>**SupportingText**

Gets or sets the text displayed as the supporting text of the input.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text displayed as the content of the input. It is set by the control from Date and Format, and cannot be changed by the user.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text of the input.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurface - Dark: MaterialDarkTheme.OnSurface

<br>

### <a id="properties-trailingicon"/>**TrailingIcon**

Gets or sets a trailing icon (bitmap image) displayed on the input. This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null. MaterialPicker, MaterialDatePicker and MaterialTimePicker default to MaterialIcon.Picker, MaterialIcon.DatePicker and MaterialIcon.TimePicker respectively.

Remarks: For more options see MaterialIconButton.

<br>

### <a id="properties-trailingiconcommand"/>**TrailingIconCommand**

Gets or sets the command to invoke when the trailing icon is tapped. This is a bindable property.

Property type: ICommand<br>

Default value: A command that focuses the input.

<br>

### <a id="properties-trailingiconcommandparameter"/>**TrailingIconCommandParameter**

Gets or sets the parameter to pass to TrailingIconCommand. This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-trailingicontintcolor"/>**TrailingIconTintColor**

Gets or sets the color for the trailing icon of the input.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-type"/>**Type**

Gets or sets the input type according to MaterialInputType.
 This is a bindable property.

Property type: MaterialInputType<br>

| Name | Value | Description |
| --- | --: | --- |
| Filled | 0 | Filled input type. |
| Outlined | 1 | Outlined input type. |

Default value: MaterialInputType.Filled

<br>

### <a id="properties-unfocusedcommand"/>**UnfocusedCommand**

Gets or sets the command to invoke when the input loses focus. This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command is executed with a null parameter.

<br>

## Events

### <a id="events-dateselected"/>**DateSelected**

Occurs when the selected date changes.

Remarks: It isn't raised when a new MinimumDate or MaximumDate moves the date into the range.

<br>

### <a id="events-focused"/>**Focused**

Occurs when the input gains focus.

<br>

### <a id="events-unfocused"/>**Unfocused**

Occurs when the input loses focus.

<br>

## Known issues and pending features

* [iOS] FontAttributes doesn't work
 * [iOS] Horizontal text alignment doesn't work when there is a date selected
 * [Android] Use the colors defined in Material in the date picker dialog
 * [macOS] Doesn't respond when the control area is tapped
 * [macOS] HorizontalTextAlignment is not supported
