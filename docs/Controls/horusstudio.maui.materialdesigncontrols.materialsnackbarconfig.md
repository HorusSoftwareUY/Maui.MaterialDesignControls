# MaterialSnackbarConfig

User-defined configuration to display a Snackbar.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialSnackbarConfig → [Object](https://learn.microsoft.com/en-us/dotnet/api/system.object)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialSnackbar.gif)

### C# sample

```csharp
IMaterialSnackbar _snackbar = ...
var config = new MaterialSnackbarConfig("Lorem ipsum dolor sit amet")
{
    LeadingIcon = new MaterialSnackbarConfig.IconConfig("info.png", () => Console.WriteLine("Leading icon tapped!")),
    TrailingIcon = new MaterialSnackbarConfig.IconConfig("ic_close.png", () => Console.WriteLine("Trailing icon tapped!"))
};
_snackbar.Show(config);
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/SnackbarPage.xaml)

## Properties

### <a id="properties-action"/>**Action**

Gets or sets the configuration of the action button, if any.

Property type: ActionConfig<br>

Default value: null

<br>

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with the snackbar.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

Remarks: When set, the AutomationId is also used as a base identifier for its internal elements:
 - The snackbar's message label uses the identifier "{AutomationId}_Message".
 - The snackbar's leading icon uses the identifier "{AutomationId}_LeadingIcon".
 - The snackbar's trailing icon uses the identifier "{AutomationId}_TrailingIcon".
 - The snackbar's action button uses the identifier "{AutomationId}_Action".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
 
 Note: On Android, the value assigned to this AutomationId property
 will be mapped to the native Android property ContentDescription (content-desc),
 unlike most other controls where it maps to the Id (resource-id) property.

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets the background color of the snackbar.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseSurface - Dark: MaterialDarkTheme.InverseSurface

<br>

### <a id="properties-characterspacing"/>**CharacterSpacing**

Gets or sets the text character spacing of the snackbar.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 0

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius of the snackbar.

Property type: [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

Default value: 8

<br>

### <a id="properties-defaultactioncolor"/>**DefaultActionColor**

Action text color to be applied by default to every Snackbar that doesn't set one.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InversePrimary - Dark: MaterialDarkTheme.InversePrimary

<br>

### <a id="properties-defaultactionsize"/>**DefaultActionSize**

Action font size to be applied by default to every Snackbar that doesn't set one.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyMedium

<br>

### <a id="properties-defaultactiontextdecorations"/>**DefaultActionTextDecorations**

Action text decorations to be applied by default to every Snackbar that doesn't set one.

Property type: [TextDecorations](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.textdecorations)<br>

Default value: TextDecorations.None

<br>

### <a id="properties-defaultbackgroundcolor"/>**DefaultBackgroundColor**

Background color to be applied by default to every Snackbar that doesn't set one.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseSurface - Dark: MaterialDarkTheme.InverseSurface

<br>

### <a id="properties-defaultcharacterspacing"/>**DefaultCharacterSpacing**

Text character spacing to be applied by default to every Snackbar that doesn't set one.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 0

<br>

### <a id="properties-defaultcornerradius"/>**DefaultCornerRadius**

Corner radius to be applied by default to every Snackbar that doesn't set one.

Property type: [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

Default value: 8

<br>

### <a id="properties-defaultduration"/>**DefaultDuration**

Duration to be applied by default to every Snackbar that doesn't set one.

Property type: [TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan)<br>

Default value: 3 seconds

Remarks: A value less than or equal to zero keeps the snackbar visible until it is dismissed.

<br>

### <a id="properties-defaultfontattributes"/>**DefaultFontAttributes**

Font attributes (bold, italic or neither) to be applied by default to the text of every Snackbar that doesn't set them.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-defaultfontsize"/>**DefaultFontSize**

Text font size to be applied by default to every Snackbar that doesn't set one.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyMedium

<br>

### <a id="properties-defaulticoncolor"/>**DefaultIconColor**

Icon color to be applied by default to every Snackbar that doesn't set one.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseOnSurface - Dark: MaterialDarkTheme.InverseOnSurface

<br>

### <a id="properties-defaulticonsize"/>**DefaultIconSize**

Icon size to be applied by default to every Snackbar that doesn't set one.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 24

<br>

### <a id="properties-defaultlinebreakmode"/>**DefaultLineBreakMode**

Line break mode to be applied by default to the Message of every Snackbar that doesn't set one.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.WordWrap

<br>

### <a id="properties-defaultmargin"/>**DefaultMargin**

Margin to be applied by default to every Snackbar that doesn't set one.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: 24

<br>

### <a id="properties-defaultpadding"/>**DefaultPadding**

Padding to be applied by default to every Snackbar that doesn't set one.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: 16

<br>

### <a id="properties-defaultposition"/>**DefaultPosition**

Position to be applied by default to every Snackbar that doesn't set one.

Property type: MaterialSnackbarPosition<br>

| Name | Value | Description |
| --- | --: | --- |
| Bottom | 0 | Displayed at the bottom of the screen. |
| Top | 1 | Displayed at the top of the screen. |

Default value: MaterialSnackbarPosition.Bottom

<br>

### <a id="properties-defaultspacing"/>**DefaultSpacing**

Spacing between components to be applied by default to every Snackbar that doesn't set one.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 16

<br>

### <a id="properties-defaulttextcolor"/>**DefaultTextColor**

Text color to be applied by default to every Snackbar that doesn't set one.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseOnSurface - Dark: MaterialDarkTheme.InverseOnSurface

<br>

### <a id="properties-duration"/>**Duration**

Gets or sets how long the snackbar is displayed.

Property type: [TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan)<br>

Default value: 3 seconds

Remarks: A value less than or equal to zero keeps the snackbar visible until it is dismissed.

<br>

### <a id="properties-fontattributes"/>**FontAttributes**

Gets or sets a value that indicates whether the font for the text of the snackbar is bold, italic, or neither.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the text font size of the snackbar.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyMedium

<br>

### <a id="properties-leadingicon"/>**LeadingIcon**

Gets or sets the configuration of the leading icon, if any.

Property type: IconConfig<br>

Default value: null

<br>

### <a id="properties-linebreakmode"/>**LineBreakMode**

Gets or sets how the Message is shown when its length overflows the size of the snackbar.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.WordWrap

<br>

### <a id="properties-margin"/>**Margin**

Gets or sets the margin of the snackbar.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: 24

<br>

### <a id="properties-message"/>**Message**

Gets the text to be displayed on the snackbar.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

<br>

### <a id="properties-ondismissed"/>**OnDismissed**

Gets or sets an action to be executed when the snackbar is dismissed.

Property type: [Action](https://learn.microsoft.com/en-us/dotnet/api/system.action)<br>

Default value: null

Remarks: It is invoked whether the snackbar was shown with Show or ShowAsync, and whether it is dismissed by its duration, its action button or a cancellation.

<br>

### <a id="properties-padding"/>**Padding**

Gets or sets the padding of the snackbar.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: 16

<br>

### <a id="properties-position"/>**Position**

Gets or sets the position of the snackbar on the screen.

Property type: MaterialSnackbarPosition<br>

| Name | Value | Description |
| --- | --: | --- |
| Bottom | 0 | Displayed at the bottom of the screen. |
| Top | 1 | Displayed at the top of the screen. |

Default value: MaterialSnackbarPosition.Bottom

<br>

### <a id="properties-spacing"/>**Spacing**

Gets or sets the space between the snackbar components.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 16

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the text color of the snackbar.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.InverseOnSurface - Dark: MaterialDarkTheme.InverseOnSurface

<br>

### <a id="properties-trailingicon"/>**TrailingIcon**

Gets or sets the configuration of the trailing icon, if any.

Property type: IconConfig<br>

Default value: null

<br>

## Known issues and pending features

* Add FontFamily configuration
