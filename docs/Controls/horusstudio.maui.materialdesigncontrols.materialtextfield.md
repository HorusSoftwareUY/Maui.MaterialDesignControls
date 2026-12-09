# MaterialTextField

Text fields let users enter text into a UI and follow Material Design Guidelines. [See more](https://m3.material.io/components/text-fields/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialTextField → MaterialInputBase

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialTextField.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialTextField
    Placeholder="Enter text here" />
```

### C# sample

```csharp
var textField = new MaterialTextField
{
    Placeholder = "Enter text here"
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/TextFieldPage.xaml)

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

Gets or sets the number of device-independent units between characters of the text displayed by the text field.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyLarge: 0.5

<br>

### <a id="properties-clearbuttonvisibility"/>**ClearButtonVisibility**

Gets or sets the behavior of the clear text button on this text field. This is a bindable
 property.

Property type: [ClearButtonVisibility](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.clearbuttonvisibility)<br>

Default value: ClearButtonVisibility.Never

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the input, in device-independent units. This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: Filled: CornerRadius(4,4,0,0) - Outlined: CornerRadius(4)

Remarks: When Type is MaterialInputType.Filled, only the top corners of the value are used: the bottom corners are always 0.

<br>

### <a id="properties-cursorcolor"/>**CursorColor**

Gets or sets the color of the cursor (caret).
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

Remarks: This property only works on iOS, Mac Catalyst and Android API 29 or later.

<br>

### <a id="properties-cursorposition"/>**CursorPosition**

Gets or sets the cursor position of the input. This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 0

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

Gets or sets whether the font of this text field scales automatically according
 to the operating system settings. This is a bindable property.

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

### <a id="properties-internalentry"/>**InternalEntry**

Internal implementation of the Entry control.

Property type: [Entry](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.entry)<br>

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

### <a id="properties-ispassword"/>**IsPassword**

Gets or sets whether the input hides the entered text (password input).
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

<br>

### <a id="properties-isreadonly"/>**IsReadOnly**

Gets or sets whether the user is prevented from modifying the text.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

Remarks: Unlike IsEnabled, this property does not alter the visual appearance of the control. While it is true, `Focus()` returns false.

<br>

### <a id="properties-isspellcheckenabled"/>**IsSpellCheckEnabled**

Gets or sets whether spell checking is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: False

<br>

### <a id="properties-istextpredictionenabled"/>**IsTextPredictionEnabled**

Gets or sets whether text prediction and automatic text correction are enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: True

<br>

### <a id="properties-keyboard"/>**Keyboard**

Gets or sets the keyboard type of the input.
 This is a bindable property.

Property type: [Keyboard](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.keyboard)<br>

Default value: Keyboard.Text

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

### <a id="properties-maxlength"/>**MaxLength**

Gets or sets the maximum length of the input text. This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: [Int32.MaxValue](https://docs.microsoft.com/en-us/dotnet/api/system.int32.maxvalue)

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

### <a id="properties-returncommand"/>**ReturnCommand**

Gets or sets the command to run when the user presses the return key, either
 physically or on the on-screen keyboard.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

<br>

### <a id="properties-returncommandparameter"/>**ReturnCommandParameter**

Gets or sets the parameter to pass to ReturnCommand.
 This is a bindable property.

Property type: [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)<br>

Default value: null

<br>

### <a id="properties-returntype"/>**ReturnType**

Gets or sets what the return key on the on-screen keyboard should look like.
 This is a bindable property.

Property type: [ReturnType](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.returntype)<br>

Default value: ReturnType.Default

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

Gets or sets the text displayed as the content of the input.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-textchangedcommand"/>**TextChangedCommand**

Gets or sets the command to invoke when the text changes. This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command is executed with a null parameter.

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text of the input.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurface - Dark: MaterialDarkTheme.OnSurface

<br>

### <a id="properties-texttransform"/>**TextTransform**

Gets or sets the text transform applied to the input text.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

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

### <a id="properties-verticaltextalignment"/>**VerticalTextAlignment**

Gets or sets the vertical text alignment. This is a bindable property.

Property type: [TextAlignment](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.textalignment)<br>

Default value: TextAlignment.Start

<br>

## Events

### <a id="events-focused"/>**Focused**

Occurs when the input gains focus.

<br>

### <a id="events-textchanged"/>**TextChanged**

Occurs when the text of the input changes.

<br>

### <a id="events-unfocused"/>**Unfocused**

Occurs when the input loses focus.

<br>

## Known issues and pending features

* [iOS] FontAttributes doesn't work
