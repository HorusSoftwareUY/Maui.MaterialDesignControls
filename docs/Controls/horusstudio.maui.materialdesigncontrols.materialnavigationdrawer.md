# MaterialNavigationDrawer

Navigation drawers let people switch between UI views on larger devices and follow Material Design Guidelines. [See more](https://m3.material.io/components/navigation-drawer/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialNavigationDrawer → [ContentView](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.contentview)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialNavigationDrawer.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialNavigationDrawer
        Command="{Binding TestCommand}"
        ItemsSource="{Binding Items}" />
```

### C# sample

```csharp
var navigationDrawer = new MaterialNavigationDrawer
{
    Command = TestCommand,
    ItemsSource = Items
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/NavigationDrawerPage.xaml)

## Properties

### <a id="properties-activeindicatorbackgroundcolor"/>**ActiveIndicatorBackgroundColor**

Gets or sets the background color of the active indicator (the selected item).
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.PrimaryContainer - Dark: MaterialDarkTheme.PrimaryContainer

<br>

### <a id="properties-activeindicatorcornerradius"/>**ActiveIndicatorCornerRadius**

Gets or sets the corner radius of the active indicator.
 This is a bindable property.

Property type: [Single](https://learn.microsoft.com/en-us/dotnet/api/system.single)<br>

Default value: 28.0f

<br>

### <a id="properties-activeindicatorlabelcolor"/>**ActiveIndicatorLabelColor**

Gets or sets the label and icon color of the selected item.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnPrimaryContainer - Dark: MaterialDarkTheme.OnPrimaryContainer

<br>

### <a id="properties-badgebackgroundcolor"/>**BadgeBackgroundColor**

Gets or sets the background color for the badge.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Colors.Transparent

<br>

### <a id="properties-badgefontfamily"/>**BadgeFontFamily**

Gets or sets the font family for the badge label.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-badgefontsize"/>**BadgeFontSize**

Gets or sets the font size for the badge label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.LabelLarge / Tablet: 17 - Phone: 14

<br>

### <a id="properties-badgetextcolor"/>**BadgeTextColor**

Gets or sets the text color for the badge.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-badgetype"/>**BadgeType**

Gets or sets the badge type.
 This is a bindable property.

Property type: MaterialBadgeType<br>

| Name | Value | Description |
| --- | --: | --- |
| Small | 0 | Small badge: a dot without text. |
| Large | 1 | Large badge: displays its text. |

Default value: MaterialBadgeType.Large

<br>

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when an enabled item is tapped.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: The tapped MaterialNavigationDrawerItem is passed as the command parameter, and it is selected before the command runs.
 The command runs only when ICommand.CanExecute returns true.

<br>

### <a id="properties-disabledlabelcolor"/>**DisabledLabelColor**

Gets or sets the text and icon color for items that are disabled.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Disable - Dark: MaterialDarkTheme.Disable

<br>

### <a id="properties-dividercolor"/>**DividerColor**

Gets or sets the color for the divider.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OutlineVariant - Dark: MaterialDarkTheme.OutlineVariant

<br>

### <a id="properties-dividertype"/>**DividerType**

Gets or sets whether dividers are displayed between sections, between items, or not at all.
 This is a bindable property.

Property type: MaterialNavigationDrawerDividerType<br>

Default value: Dividers between sections: MaterialNavigationDrawerDividerType.Section

<br>

### <a id="properties-headlinecharactersspacing"/>**HeadlineCharactersSpacing**

Gets or sets the spacing between characters of the headline.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.TitleSmall

<br>

### <a id="properties-headlinefontattributes"/>**HeadlineFontAttributes**

Gets or sets the text style of the headline.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-headlinefontautoscalingenabled"/>**HeadlineFontAutoScalingEnabled**

Gets or sets whether the headline reflects the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-headlinefontfamily"/>**HeadlineFontFamily**

Gets or sets the font family for the headline.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-headlinefontsize"/>**HeadlineFontSize**

Gets or sets the font size of the headline.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.TitleSmall / Tablet: 17 - Phone: 14

<br>

### <a id="properties-headlinemargin"/>**HeadlineMargin**

Gets or sets the margin of the headline label.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(4, 16)

<br>

### <a id="properties-headlinetextcolor"/>**HeadlineTextColor**

Gets or sets the color for the text of the headline.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-headlinetexttransform"/>**HeadlineTextTransform**

Gets or sets the casing of the headline.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-iconsize"/>**IconSize**

Gets or sets the icon size for the leading and trailing icons.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 24

<br>

### <a id="properties-itemheightrequest"/>**ItemHeightRequest**

Gets or sets the height for each item.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 56.0

<br>

### <a id="properties-itemssource"/>**ItemsSource**

Gets or sets the items displayed by the navigation drawer.
 This is a bindable property.

Property type: [IEnumerable&lt;MaterialNavigationDrawerItem&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1)<br>

Default value: null

Remarks: Items are grouped into sections by their Headline.

<br>

### <a id="properties-itemtemplate"/>**ItemTemplate**

Gets or sets the template used to display each item from ItemsSource.
 This is a bindable property.

Property type: [DataTemplate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.datatemplate)<br>

Default value: null

Remarks: When it is null, a default item layout is used.

<br>

### <a id="properties-labelcharactersspacing"/>**LabelCharactersSpacing**

Gets or sets the spacing between characters of each item label.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontTracking.LabelLarge

<br>

### <a id="properties-labelcolor"/>**LabelColor**

Gets or sets the text and icon color for each item that is not selected.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-labelfontattributes"/>**LabelFontAttributes**

Gets or sets the text style of each item.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-labelfontautoscalingenabled"/>**LabelFontAutoScalingEnabled**

Gets or sets whether the item labels reflect the text scaling preferences set in the operating system.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-labelfontfamily"/>**LabelFontFamily**

Gets or sets the font family for each item.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-labelfontsize"/>**LabelFontSize**

Gets or sets the font size for each item.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.LabelLarge / Tablet: 17 - Phone: 14

<br>

### <a id="properties-labeltexttransform"/>**LabelTextTransform**

Gets or sets the casing of the label of each item.
 This is a bindable property.

Property type: [TextTransform](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.texttransform)<br>

Default value: TextTransform.Default

<br>

### <a id="properties-sectiontemplate"/>**SectionTemplate**

Gets or sets the template used to display each section headline.
 This is a bindable property.

Property type: [DataTemplate](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.datatemplate)<br>

Default value: null

Remarks: When it is null, a default headline label is used.

<br>

### <a id="properties-touchanimation"/>**TouchAnimation**

Gets or sets a custom animation to be executed when an item is touched.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-touchanimationtype"/>**TouchAnimationType**

Gets or sets an animation to be executed when an item is touched.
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
