# MaterialRating

Ratings provide insight regarding others' opinions and experiences, and can allow the user to submit a rating of their own.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialRating → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialRating.jpg)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialRating
        Label="How do you rate....?"
        Value="1"/>
```

### C# sample

```csharp
var rating = new MaterialRating()
{
    Label = "How do you rate....?",
    Value = 1
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/RatingPage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The label uses the identifier "{AutomationId}_Label".
 - Item buttons use the identifier "{AutomationId}_Item_{index}".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the spacing between characters of the label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.BodyLarge

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets the text style of the label.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-fontautoscalingenabled"/>**FontAutoScalingEnabled**

Gets or sets whether the label reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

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

Default value: MaterialFontSize.BodyLarge / Tablet: 19 - Phone: 16

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the rating control is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-itemsperrow"/>**ItemsPerRow**

Gets or sets the number of items per row in the rating.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 5

<br>

### <a id="properties-itemssize"/>**ItemsSize**

Gets or sets the number of items in the rating.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 5

Remarks: It is ignored when both SelectedIconsSource and UnselectedIconsSource are set.

<br>

### <a id="properties-label"/>**Label**

Gets or sets the label text.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-labelcolor"/>**LabelColor**

Gets or sets the color for the label.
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

### <a id="properties-selectediconsource"/>**SelectedIconSource**

Gets or sets the image displayed on every rating item when it is selected.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: When no icon is set, the rating draws star icons.

<br>

### <a id="properties-selectediconssource"/>**SelectedIconsSource**

Gets or sets a different image for each rating item when it is selected.
 This is a bindable property.

Property type: [IEnumerable&lt;ImageSource&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

Default value: null

Remarks: It is used only when SelectedIconSource is not set.
 When both SelectedIconsSource and UnselectedIconsSource are set,
 the number of items is the smaller of their counts and ItemsSize is ignored.

<br>

### <a id="properties-strokecolor"/>**StrokeColor**

Gets or sets the stroke color of the default star icons.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Theme: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

Remarks: It is also used to fill the selected stars. It has no effect when custom icons are set.

<br>

### <a id="properties-strokethickness"/>**StrokeThickness**

Gets or sets the stroke thickness of the default star icons.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 2

Remarks: It has no effect when custom icons are set.

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when a rating item is touched.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets an animation to be executed when a rating item is touched.
 This is a bindable property.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

Default value: TouchAnimationTypes.Fade

<br>

### <a id="properties-unselectediconsource"/>**UnselectedIconSource**

Gets or sets the image displayed on every rating item when it is not selected.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

Remarks: When no icon is set, the rating draws star icons.

<br>

### <a id="properties-unselectediconssource"/>**UnselectedIconsSource**

Gets or sets a different image for each rating item when it is not selected.
 This is a bindable property.

Property type: [IEnumerable&lt;ImageSource&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

Default value: null

Remarks: It is used only when UnselectedIconSource is not set.
 When both SelectedIconsSource and UnselectedIconsSource are set,
 the number of items is the smaller of their counts and ItemsSize is ignored.

<br>

### <a id="properties-value"/>**Value**

Gets or sets the value of the rating: the number of selected items.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 0

Remarks: Tapping an item sets the value to its position (starting at 1). Tapping the first item when the value is 1 resets it to 0.

<br>

### <a id="properties-valuechangedcommand"/>**ValueChangedCommand**

Gets or sets the command to invoke when the value changes.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The command runs whenever Value changes, including when it is set in code, and only when ICommand.CanExecute returns true. The command parameter is the new value.

<br>

## Events

### <a id="events-valuechanged"/>**ValueChanged**

Occurs when the value changes, including when it is set in code.

<br>
