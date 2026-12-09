# MaterialSlider

Sliders let users make selections from a range of values and follow Material Design Guidelines. [See more](https://m3.material.io/components/sliders/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialSlider → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSlider.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialSlider
    Label="Only label"
    Value="{Binding Value}"
    BackgroundColor="{x:Static material:MaterialLightTheme.SurfaceContainer}" />
```

### C# sample

```csharp
var slider = new MaterialSlider
{
    Label = "Slider",
    Value = 0.5
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SliderPage.xaml)

## Properties

### <a id="properties-activetrackcolor"/>**ActiveTrackColor**

Gets or sets the color for the active track.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The Slider control uses the same AutomationId value.
 - The label uses the identifier "{AutomationId}_Label".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets the color drawn around the thumb (the thumb shadow).
 Set it to the background color of the slider's container for a proper design.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: null

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the spacing between characters of the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyMedium

<br>

### <a id="properties-dragcompletedcommand"/>**DragCompletedCommand**

Gets or sets the command executed at the end of a drag action.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

<br>

### <a id="properties-dragstartedcommand"/>**DragStartedCommand**

Gets or sets the command executed at the beginning of a drag action.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets a value that indicates whether the font of the label is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

<br>

### <a id="properties-fontautoscalingenabled"/>**FontAutoScalingEnabled**

Gets or sets whether the label reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

Remarks: Typically this should always be enabled for accessibility reasons.

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the font size of the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge

<br>

### <a id="properties-inactivetrackcolor"/>**InactiveTrackColor**

Gets or sets the color for the inactive track.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.SecondaryContainer - Dark: MaterialDarkTheme.SecondaryContainer

<br>

### <a id="properties-internalslider"/>**InternalSlider**

Internal implementation of the Slider control.

Property type: [Slider](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.slider)<br>

Remarks: This property can affect the internal behavior of this control. Use only if you fully understand the potential impact.

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the slider is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-label"/>**Label**

Gets or sets the text for the label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-labelcolor"/>**LabelColor**

Gets or sets the color for the text of the label.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-labeltransform"/>**LabelTransform**

Gets or sets the casing of the label.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-maximum"/>**Maximum**

Gets or sets the maximum value of the slider.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 1

<br>

### <a id="properties-maximumcharacterspacing"/>**MaximumCharacterSpacing**

Gets or sets the spacing between characters of the maximum label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyMedium

<br>

### <a id="properties-maximumfontattributes"/>**MaximumFontAttributes**

Gets or sets a value that indicates whether the font of the maximum label is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

<br>

### <a id="properties-maximumfontautoscalingenabled"/>**MaximumFontAutoScalingEnabled**

Gets or sets whether the maximum label reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

Remarks: Typically this should always be enabled for accessibility reasons.

<br>

### <a id="properties-maximumfontfamily"/>**MaximumFontFamily**

Gets or sets the font family for the maximum label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-maximumfontsize"/>**MaximumFontSize**

Gets or sets the font size of the maximum label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge

<br>

### <a id="properties-maximumimagesource"/>**MaximumImageSource**

Gets or sets the image displayed on the maximum side.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: The image is shown, instead of MaximumLabel, only when ShowIcons is true.

<br>

### <a id="properties-maximumlabel"/>**MaximumLabel**

Gets or sets the text for the maximum label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-maximumlabelcolor"/>**MaximumLabelColor**

Gets or sets the color for the text of the maximum label.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-maximumlabeltransform"/>**MaximumLabelTransform**

Gets or sets the casing of the maximum label.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-minimum"/>**Minimum**

Gets or sets the minimum value of the slider.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 0

<br>

### <a id="properties-minimumcharacterspacing"/>**MinimumCharacterSpacing**

Gets or sets the spacing between characters of the minimum label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyMedium

<br>

### <a id="properties-minimumfontattributes"/>**MinimumFontAttributes**

Gets or sets a value that indicates whether the font of the minimum label is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

<br>

### <a id="properties-minimumfontautoscalingenabled"/>**MinimumFontAutoScalingEnabled**

Gets or sets whether the minimum label reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

Remarks: Typically this should always be enabled for accessibility reasons.

<br>

### <a id="properties-minimumfontfamily"/>**MinimumFontFamily**

Gets or sets the font family for the minimum label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-minimumfontsize"/>**MinimumFontSize**

Gets or sets the font size of the minimum label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyLarge

<br>

### <a id="properties-minimumimagesource"/>**MinimumImageSource**

Gets or sets the image displayed on the minimum side.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: The image is shown, instead of MinimumLabel, only when ShowIcons is true.

<br>

### <a id="properties-minimumlabel"/>**MinimumLabel**

Gets or sets the text for the minimum label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-minimumlabelcolor"/>**MinimumLabelColor**

Gets or sets the color for the text of the minimum label.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-minimumlabeltransform"/>**MinimumLabelTransform**

Gets or sets the casing of the minimum label.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-showicons"/>**ShowIcons**

Gets or sets whether MinimumImageSource and MaximumImageSource are shown.
 When an image is shown, it replaces the minimum or maximum label.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-showvalueindicator"/>**ShowValueIndicator**

Gets or sets whether the value indicator is shown while the thumb is dragged.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-thumbcolor"/>**ThumbColor**

Gets or sets the thumb color.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-thumbheight"/>**ThumbHeight**

Gets or sets the thumb height.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 44

<br>

### <a id="properties-thumbimagesource"/>**ThumbImageSource**

Gets or sets an image displayed as the thumb.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: On iOS, it's recommended to also set BackgroundColor, which is drawn behind the thumb image.

<br>

### <a id="properties-thumbwidth"/>**ThumbWidth**

Gets or sets the thumb width.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 4

<br>

### <a id="properties-trackcornerradius"/>**TrackCornerRadius**

Gets or sets the track corner radius for the slider control.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 10

<br>

### <a id="properties-trackheight"/>**TrackHeight**

Gets or sets the track height for the slider control.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 16

<br>

### <a id="properties-trackimagesource"/>**TrackImageSource**

Gets or sets an image displayed as the track of the slider control.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: Setting this property makes ActiveTrackColor and InactiveTrackColor transparent.

<br>

### <a id="properties-userinteractionenabled"/>**UserInteractionEnabled**

Gets or sets whether the user can interact with the slider.
 Unlike IsEnabled, it doesn't change the visual state of the control.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-value"/>**Value**

Gets or sets the value of the slider.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 0

<br>

### <a id="properties-valuechangedcommand"/>**ValueChangedCommand**

Gets or sets the command executed when Value changes.
 The command parameter is the ValueChangedEventArgs of the change.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

<br>

### <a id="properties-valueindicatorbackgroundcolor"/>**ValueIndicatorBackgroundColor**

Gets or sets the background color of the value indicator.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseSurface - Dark: MaterialDarkTheme.InverseSurface

<br>

### <a id="properties-valueindicatorfontsize"/>**ValueIndicatorFontSize**

Gets or sets the font size of the value indicator text.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyMedium

<br>

### <a id="properties-valueindicatorformat"/>**ValueIndicatorFormat**

Gets or sets the format of the value indicator text. The value is formatted with [string.Format](https://docs.microsoft.com/en-us/dotnet/api/system.string.format).
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: {0:0.00}

<br>

### <a id="properties-valueindicatorsize"/>**ValueIndicatorSize**

Gets or sets the value indicator size.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 44

<br>

### <a id="properties-valueindicatortextcolor"/>**ValueIndicatorTextColor**

Gets or sets the text color of the value indicator.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseOnSurface - Dark: MaterialDarkTheme.InverseOnSurface

<br>

## Events

### <a id="events-dragcompleted"/>**DragCompleted**

Occurs at the end of a drag action.

<br>

### <a id="events-dragstarted"/>**DragStarted**

Occurs at the beginning of a drag action.

<br>

### <a id="events-valuechanged"/>**ValueChanged**

Occurs when Value changes, before ValueChangedCommand runs.

<br>
