# MaterialTopAppBar

Top app bars display navigation, actions, and text at the top of a screen, and follow Material Design Guidelines. [See more](https://m3.material.io/components/top-app-bar/overview).

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: MaterialTopAppBar → [Grid](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.grid)

<br>

![](https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialTopAppbar.gif)

### XAML sample

```csharp
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"

<material:MaterialTopAppBar
    Headline="Large type"
    Description="Description text"
    LeadingIconCommand="{Binding LeadingIconTapCommand}"
    LeadingIcon="ic_back_b.png"
    ScrollViewName="scrollView"
    Type="Large" />
```

### C# sample

```csharp
var topAppBar = new MaterialTopAppBar
{
    Headline = "Large type",
    Description = "Description text",
    LeadingIconCommand = LeadingIconTapCommand,
    LeadingIcon = "ic_back_b.png",
    ScrollViewName = "scrollView",
    Type = MaterialTopAppBarType.Large
};
```

[See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/TopAppBarPage.xaml)

## Properties

### <a id="properties-automationid"/>**AutomationId**

Gets or sets a value that allows the automation framework to find and interact with this element.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Remarks: This value may only be set once on an element.
 
 When set on this control, the AutomationId is also used as a base identifier for its internal elements:
 - The headline label uses the identifier "{AutomationId}_Headline".
 - The description label uses the identifier "{AutomationId}_Description".
 - The leading icon button uses the identifier "{AutomationId}_LeadingIcon".
 - The leading icon button's busy indicator uses the identifier "{AutomationId}_LeadingIconBusyIndicator".
 - Trailing icon buttons use the identifier "{AutomationId}_TrailingIcon_{index}".
 - Trailing icon buttons' busy indicators use the identifier "{AutomationId}_TrailingIconBusyIndicator_{index}".
 
 This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.

<br>

### <a id="properties-busyindicatorcolor"/>**BusyIndicatorColor**

Gets or sets the color for the busy indicators.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Primary - Dark: MaterialDarkTheme.Primary

<br>

### <a id="properties-busyindicatorsize"/>**BusyIndicatorSize**

Gets or sets the size for the busy indicators.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 24.0

<br>

### <a id="properties-description"/>**Description**

Gets or sets the description text displayed on the top app bar.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-descriptioncolor"/>**DescriptionColor**

Gets or sets the color for the description text of the top app bar.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-descriptionfontattributes"/>**DescriptionFontAttributes**

Gets or sets a value that indicates whether the font of this top app bar description text is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-descriptionfontfamily"/>**DescriptionFontFamily**

Gets or sets the font family for the description text of this top app bar.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-descriptionfontsize"/>**DescriptionFontSize**

Gets or sets the size of the font for the description text of this top app bar.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.BodyMedium / Tablet: 17 - Phone: 14

<br>

### <a id="properties-descriptionlinebreakmode"/>**DescriptionLineBreakMode**

Gets or sets the line break mode for the description text of this top app bar.
 This is a bindable property.

Property type: [LineBreakMode](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.linebreakmode)<br>

Default value: LineBreakMode.WordWrap

<br>

### <a id="properties-descriptionmarginadjustment"/>**DescriptionMarginAdjustment**

Gets or sets an adjustment for the margins of the description text.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(10, 8, 10, 16)

Remarks: Only the Top and Bottom values are applied; the Left and Right values of the Thickness are ignored.

<br>

### <a id="properties-headline"/>**Headline**

Gets or sets the headline text displayed on the top app bar.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-headlinecolor"/>**HeadlineColor**

Gets or sets the color for the headline text of the top app bar.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.Text - Dark: MaterialDarkTheme.Text

<br>

### <a id="properties-headlinefontattributes"/>**HeadlineFontAttributes**

Gets or sets a value that indicates whether the font of this top app bar headline text is bold, italic, or neither.
 This is a bindable property.

Property type: [FontAttributes](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.fontattributes)<br>

Default value: FontAttributes.None

<br>

### <a id="properties-headlinefontfamily"/>**HeadlineFontFamily**

Gets or sets the font family for the headline text of this top app bar.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: MaterialFontFamily.Default

<br>

### <a id="properties-headlinefontsize"/>**HeadlineFontSize**

Gets or sets the size of the font for the headline text of this top app bar.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: MaterialFontSize.HeadlineLarge / Tablet: 44 - Phone: 32

Remarks: The Medium and Large types set the headline size to MaterialFontSize.HeadlineSmall and MaterialFontSize.HeadlineMedium, respectively.

<br>

### <a id="properties-headlinemarginadjustment"/>**HeadlineMarginAdjustment**

Gets or sets an adjustment for the margins of the headline text.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: default(Thickness)

Remarks: Only the Top and Bottom values are applied; the Left and Right values of the Thickness are ignored.

<br>

### <a id="properties-iconbuttontouchanimation"/>**IconButtonTouchAnimation**

Gets or sets a custom animation to be executed when the leading or a trailing icon button is touched.
 When set, it overrides IconButtonTouchAnimationType.
 This is a bindable property.

Property type: ITouchAnimation<br>

Default value: null

<br>

### <a id="properties-iconbuttontouchanimationtype"/>**IconButtonTouchAnimationType**

Gets or sets the animation to be executed when the leading or a trailing icon button is touched.
 The animation runs when the icon button is pressed and reverts when it's released.
 This is a bindable property.

Property type: TouchAnimationTypes<br>

| Name | Value | Description |
| --- | --: | --- |
| None | 0 | None: No animation runs. |
| Fade | 1 | Fade: Represents an animation that simulates a "fade" effect by changing the opacity of the target element. |
| Scale | 2 | Scale: Represents an animation that simulates a "sunken" effect by scaling the target element down while it is pressed. |
| Bounce | 3 | Bounce: Represents an animation that scales the target element down when it is pressed and bounces it back when it is released. |

Default value: MaterialAnimation.TouchAnimationType (TouchAnimationTypes.Fade unless configured)

<br>

### <a id="properties-iconpadding"/>**IconPadding**

Gets or sets the padding of leading and trailing icons for the top app bar.
 This is a bindable property.

Property type: [Thickness](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.thickness)<br>

Default value: Thickness(12)

<br>

### <a id="properties-iconsize"/>**IconSize**

Gets or sets the size of leading and trailing icons for the top app bar.
 This is a bindable property.

Property type: [Double](https://learn.microsoft.com/en-us/dotnet/api/system.double)<br>

Default value: 48.0

<br>

### <a id="properties-icontintcolor"/>**IconTintColor**

Gets or sets the tint color of leading and trailing icons for the top app bar.
 This is a bindable property.

Property type: [Color](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.graphics.color)<br>

Default value: Light: MaterialLightTheme.OnSurfaceVariant - Dark: MaterialDarkTheme.OnSurfaceVariant

<br>

### <a id="properties-iscollapsed"/>**IsCollapsed**

Gets whether the top app bar is collapsed by the scroll of the linked ScrollView.
 This is a bindable property; its default binding mode is OneWayToSource.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-leadingicon"/>**LeadingIcon**

Gets or sets the icon of the button displayed on the left side of the top app bar.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

<br>

### <a id="properties-leadingiconcommand"/>**LeadingIconCommand**

Gets or sets the command to invoke when the leading icon button is tapped.
 The command runs only when ICommand.CanExecute returns true.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: This property is used to associate a command with the leading icon button. It's most often set in the MVVM pattern to bind callbacks back into the ViewModel.

<br>

### <a id="properties-leadingiconisbusy"/>**LeadingIconIsBusy**

Gets or sets whether the leading icon button is in a busy state (for example, while LeadingIconCommand is running).
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-scrollviewanimationlength"/>**ScrollViewAnimationLength**

Gets or sets the duration, in milliseconds, of the collapse or expand animation bound to the ScrollView element.
 This is a bindable property.

Property type: [Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32)<br>

Default value: 250

<br>

### <a id="properties-scrollviewname"/>**ScrollViewName**

Gets or sets the name of the ScrollView element to which the top app bar will be linked to run collapse or expand animations depending on the user's scroll.
 This is a bindable property.

Property type: [String](https://learn.microsoft.com/en-us/dotnet/api/system.string)<br>

Default value: null

<br>

### <a id="properties-trailingicons"/>**TrailingIcons**

Gets or sets the list of TrailingIcon items displayed as icon buttons on the right side of the top app bar.
 This is a bindable property.

Property type: [IList](https://learn.microsoft.com/en-us/dotnet/api/system.collections.ilist)<br>

Default value: null

Remarks: This property supports a maximum of 3 icon buttons; only the first 3 are displayed.

<br>

### <a id="properties-type"/>**Type**

Gets or sets the top app bar type.
 This is a bindable property.

Property type: MaterialTopAppBarType<br>

| Name | Value | Description |
| --- | --: | --- |
| CenterAligned | 0 | Center-aligned headline. |
| Small | 1 | Small, start-aligned headline next to the leading icon. |
| Medium | 2 | Medium headline below the leading icon. |
| Large | 3 | Large headline below the leading icon. |

Default value: MaterialTopAppBarType.CenterAligned

Remarks:

- <para>CenterAligned: center-aligned headline.</para>

- <para>Small: small, start-aligned headline next to the leading icon.</para>

- <para>Medium: medium headline below the leading icon.</para>

- <para>Large: large headline below the leading icon.</para>

<br>

## Known issues and pending features

* [iOS] The scroll animation lags because of the headline size change.
 * [iOS] When using `ScrollViewName` for the collapse/expand animation and setting a `Description` that wraps to more than one line, layout issues may occur. In this scenario, it's recommended to set DescriptionLineBreakMode to LineBreakMode.TailTruncation.
