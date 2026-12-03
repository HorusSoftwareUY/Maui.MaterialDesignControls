# MaterialBadge

Badges show notifications, counts, or status information on navigation items and icons and follow Material Design Guidelines. [See more](https://m3.material.io/components/badges/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialBadge → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialBadge.jpg)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialBadge
       Type="Large"
       Text="999+"/>
```

### C# sample

```csharp
var badge = new MaterialBadge()
{
    Type = MaterialBadgeType.Large, 
    Text = "999+"
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/BadgePage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element. The badge's text label uses the same value.

<br>

### <a id="properties-backgroundcolor"/>**BackgroundColor**

Gets or sets a color that describes the background color of the badge.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Error - Dark: MaterialDarkTheme.Error

<br>

### <a id="properties-cornerradius"/>**CornerRadius**

Gets or sets the corner radius for the badge, in device-independent units.
 This is a bindable property.

Property type: [CornerRadius](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.cornerradius)<br>

Default value: CornerRadius(8)

Remarks: Setting Type resets it: 3 for Small badges and 8 for Large badges.

<br>

### <a id="properties-fontfamily"/>**FontFamily**

Gets or sets the font family for the text of this badge.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-fontsize"/>**FontSize**

Gets or sets the size of the font for the text of this badge.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.LabelSmall / Tablet: 14 - Phone: 11

Remarks: Small badges show no text, so this property only applies to Large badges.

<br>

### <a id="properties-padding"/>**Padding**

Gets or sets the padding for the badge.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(4,0)

Remarks: Small badges set it to 0.

<br>

### <a id="properties-text"/>**Text**

Gets or sets the text displayed as the content of the badge.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: [string.Empty](https://docs.microsoft.com/en-us/dotnet/api/system.string.empty)

Remarks: The text is displayed only when Type is Large.

<br>

### <a id="properties-textcolor"/>**TextColor**

Gets or sets the color for the text of the badge.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnError - Dark: MaterialDarkTheme.OnError

Remarks: Small badges show no text, so this property only applies to Large badges.

<br>

### <a id="properties-type"/>**Type**

Gets or sets the badge type.
 This is a bindable property.

Property type: MaterialBadgeType<br>

| Name | Value | Description |
| --- | --: | --- |
| Small | 0 | Small badge: a dot without text. |
| Large | 1 | Large badge: displays its text. |

Default value: MaterialBadgeType.Large

Remarks: Changing the type also resets the size and CornerRadius. A Small badge hides its text and sets Padding to 0.

<br>
