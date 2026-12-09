# MaterialDesignControls Plugin for .NET MAUI <!-- omit from toc -->

<p align="center">
    <img src="resources/git_banner.png" width="500" alt="MaterialDesignControls for .NET MAUI">
</p>

MaterialDesignControls for .NET MAUI provides a collection of UI controls that follow the [Material Design 3 guidelines](https://m3.material.io/).

## Table of contents <!-- omit from toc -->
- [Demo](#demo)
- [Platform support](#platform-support)
- [Setup](#setup)
- [Getting started](#getting-started)
- [Controls](#controls)
  - [Coming soon](#coming-soon)
- [Styles](#styles)
- [Configurations](#configurations)
  - [Configuration by code](#configuration-by-code)
    - [Themes](#themes)
    - [Font sizes](#font-sizes)
    - [Font tracking (letter spacing)](#font-tracking-letter-spacing)
    - [Icons](#icons)
    - [String formats](#string-formats)
    - [Elevation](#elevation)
    - [Animations](#animations)
    - [Snackbar](#snackbar)
  - [Using Resources](#using-resources)
  - [Custom handlers](#custom-handlers)
- [Samples](#samples)
- [Release notes](#release-notes)
- [Developed by](#developed-by)
- [Contributions](#contributions)
- [License](#license)

## Demo

**Try our sample app!**

Now available for download:

- **Android:** [Install from Google Play](https://play.google.com/store/apps/details?id=com.horusstudio.maui.materialdesigncontrols.sample)
- **iOS:** [Install from TestFlight](https://testflight.apple.com/join/sgJWsvkZ)

Check out the YouTube demo video here:

[![MaterialDesignControls sample app demo video](https://img.youtube.com/vi/FyGZbp_P5os/0.jpg)](https://www.youtube.com/watch?v=FyGZbp_P5os)

## Platform support
MaterialDesignControls Plugin targets .NET 10 and provides cross-platform controls for:
* Android (API 23 / Android 6.0 or later)
* iOS (14.2 or later)
* Mac Catalyst (15.0 or later)
* Windows (upcoming)

## Setup
* Available on [NuGet](https://www.nuget.org/packages/HorusStudio.Maui.MaterialDesignControls/)
```shell
dotnet add package HorusStudio.Maui.MaterialDesignControls
```

## Getting started
To use MaterialDesignControls, register it on your `MauiAppBuilder` in the `MauiProgram.cs` file:
```csharp
var builder = MauiApp.CreateBuilder();
builder
    .UseMauiApp<App>()
    .UseMaterialDesignControls(options => 
    {
        ...
    });           
```

and initialize the components after your Application has been initialized, in `App.xaml.cs` (add `using HorusStudio.Maui.MaterialDesignControls;`):
```csharp
public App()
{
    InitializeComponent();
    MaterialDesignControls.InitializeComponents();
    ...
}           
```

To add controls to your views, add this namespace to your XAML:
```XML
...
xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
...


<material:MaterialButton ... />
...
```

## Controls
* [MaterialBadge](docs/Controls/horusstudio.maui.materialdesigncontrols.materialbadge.md)
* [MaterialButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialbutton.md)
* [MaterialCard](docs/Controls/horusstudio.maui.materialdesigncontrols.materialcard.md)
* [MaterialCheckBox](docs/Controls/horusstudio.maui.materialdesigncontrols.materialcheckbox.md)
* [MaterialChip](docs/Controls/horusstudio.maui.materialdesigncontrols.materialchip.md)
* [MaterialDatePicker](docs/Controls/horusstudio.maui.materialdesigncontrols.materialdatepicker.md)
* [MaterialDivider](docs/Controls/horusstudio.maui.materialdesigncontrols.materialdivider.md)
* [MaterialFloatingButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialfloatingbutton.md)
* [MaterialIconButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialiconbutton.md)
* [MaterialLabel](docs/Controls/horusstudio.maui.materialdesigncontrols.materiallabel.md)
* [MaterialMultilineTextField](docs/Controls/horusstudio.maui.materialdesigncontrols.materialmultilinetextfield.md)
* [MaterialNavigationDrawer](docs/Controls/horusstudio.maui.materialdesigncontrols.materialnavigationdrawer.md)
* [MaterialPicker](docs/Controls/horusstudio.maui.materialdesigncontrols.materialpicker.md)
* [MaterialProgressIndicator](docs/Controls/horusstudio.maui.materialdesigncontrols.materialprogressindicator.md)
* [MaterialRadioButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialradiobutton.md)
* [MaterialRating](docs/Controls/horusstudio.maui.materialdesigncontrols.materialrating.md)
* [MaterialSegmentedButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialsegmentedbutton.md)
* [MaterialSelection](docs/Controls/horusstudio.maui.materialdesigncontrols.materialselection.md)
* [MaterialSlider](docs/Controls/horusstudio.maui.materialdesigncontrols.materialslider.md)
* [MaterialSnackbar](docs/Controls/horusstudio.maui.materialdesigncontrols.imaterialsnackbar.md)
* [MaterialSwitch](docs/Controls/horusstudio.maui.materialdesigncontrols.materialswitch.md)
* [MaterialTextField](docs/Controls/horusstudio.maui.materialdesigncontrols.materialtextfield.md)
* [MaterialTimePicker](docs/Controls/horusstudio.maui.materialdesigncontrols.materialtimepicker.md)
* [MaterialTopAppBar](docs/Controls/horusstudio.maui.materialdesigncontrols.materialtopappbar.md)
* [MaterialViewButton](docs/Controls/horusstudio.maui.materialdesigncontrols.materialviewbutton.md)
* [MaterialViewGroup](docs/Controls/horusstudio.maui.materialdesigncontrols.materialviewgroup.md)

### Coming soon

* MaterialBottomSheet
* MaterialCodeEntry
* MaterialDialog
* MaterialDoublePicker
* MaterialSearch


## Styles
MaterialDesignControls defines several helper classes with the default configuration for colors, font sizes, font families and other global styles applied to every control:
* [MaterialAnimation](docs/Styles/horusstudio.maui.materialdesigncontrols.materialanimation.md)
* [MaterialLightTheme](docs/Styles/horusstudio.maui.materialdesigncontrols.materiallighttheme.md)
* [MaterialDarkTheme](docs/Styles/horusstudio.maui.materialdesigncontrols.materialdarktheme.md)
* [MaterialElevation](docs/Styles/horusstudio.maui.materialdesigncontrols.materialelevation.md)
* [MaterialFontFamily](docs/Styles/horusstudio.maui.materialdesigncontrols.materialfontfamily.md)
* [MaterialFontSize](docs/Styles/horusstudio.maui.materialdesigncontrols.materialfontsize.md)
* [MaterialFontTracking](docs/Styles/horusstudio.maui.materialdesigncontrols.materialfonttracking.md)
* [MaterialIcon](docs/Styles/horusstudio.maui.materialdesigncontrols.materialicon.md)
* [MaterialFormat](docs/Styles/horusstudio.maui.materialdesigncontrols.materialformat.md)

## Configurations
You can override those defaults in two different ways: entirely in C# code, or using `ResourceDictionaries`. 
```csharp
var builder = MauiApp.CreateBuilder();
builder
    .UseMauiApp<App>()
    .UseMaterialDesignControls(options => 
    {
        // Enable library logs for debug purposes
        options.EnableDebug();

        // Get the exceptions caught by the library, so you can track them or handle them as you need
        options.OnException((sender, exception) =>
        {
            System.Diagnostics.Debug.WriteLine($"EXCEPTION ON LIBRARY: {sender} - {exception}");
        });

        ...
    });           
```

If you're using custom fonts in your app, you can register them on `MaterialDesignControlsBuilder` instead of `MauiAppBuilder`, and they will be registered on your `Application` as well. You also need to tell the library which fonts to use as Regular, Medium and Default: 
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureFonts(fonts =>
        {
            fonts.AddFont("Roboto-Regular.ttf", "RobotoRegular");
            fonts.AddFont("Roboto-Medium.ttf", "RobotoMedium");
            fonts.AddFont("Roboto-Bold.ttf", "RobotoBold");
        }, new("RobotoRegular", "RobotoMedium", "RobotoRegular"));

        ...
    });  
```

### Configuration by code
#### Themes
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureThemes(
            lightTheme: new MaterialTheme
            {
                Primary = Colors.Blue,
                OnPrimary = Colors.LightBlue,
                ...
            },
            darkTheme: new MaterialTheme
            {
                Primary = Colors.SkyBlue,
                OnPrimary = Colors.DarkBlue,
                ...
            });

        ...
    });  
```

#### Font sizes
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureFontSize(new MaterialSizeOptions
        {
            BodyMedium = 18,
            LabelLarge = 15,
            ...
        });

        ...
    });  
```

#### Font tracking (letter spacing)
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureFontTracking(new MaterialSizeOptions
        {
            BodyMedium = 0.35,
            LabelLarge = 0.2,
            ...
        });

        ...
    });  
```

#### Icons
MaterialDesignControls uses default icons for `MaterialPicker`, `MaterialDatePicker` and `MaterialTimePicker`. It also uses a default icon for the error state of every input control (`MaterialInputBase`). You can override some or all of the default icons with images from your app: 
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureIcons(new MaterialIconOptions
        {
            Picker = "ic_expand.png",
            Error = "ic_error.png",
            DatePicker = "ic_date.png",
            TimePicker = "ic_time.png"
        });

        ...
    });  
```

#### String formats
You can also override the default string formats of `MaterialDatePicker` (`yyyy/MM/dd`) and `MaterialTimePicker` (`t`, the current culture's short time pattern): 
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureStringFormat(new MaterialFormatOptions
        {
            DateFormat = "dd/MM/yyyy",
            TimeFormat = "t"
        });

        ...
    });  
```

#### Elevation
You can override the `Shadow` of one or more elevation levels (`Level1` to `Level5`):
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureElevation(new MaterialElevationOptions
        {
            Level1 = new Shadow
            {
                Brush = Colors.Black,
                Radius = 4,
                Opacity = 0.3f,
                Offset = new Point(0, 2)
            },
            ...
        });

        ...
    });  
```

#### Animations
You can change the default touch animation (`Fade` by default) and error animation (`None` by default) of the controls:
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureAnimations(new MaterialAnimationOptions
        {
            TouchAnimationType = TouchAnimationTypes.Scale,
            ErrorAnimationType = ErrorAnimationTypes.Shake
        });

        ...
    });  
```

#### Snackbar
You can override the default configuration of `IMaterialSnackbar`, and optionally register your own implementation with `ConfigureSnackbar<T>`:
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...

        options.ConfigureSnackbar(new MaterialSnackbarOptions
        {
            DefaultBackgroundColor = Colors.DarkSlateGray,
            DefaultTextColor = Colors.White,
            DefaultDuration = TimeSpan.FromSeconds(5),
            ...
        });

        // Or, with your own IMaterialSnackbar implementation (options are optional):
        // options.ConfigureSnackbar<MySnackbar>(new MaterialSnackbarOptions { ... });

        ...
    });  
```

### Using Resources
If you keep your resources (colors, sizes, etc.) in ResourceDictionaries, you can also override everything detailed above without C# code. The library looks for resources whose key is the optional prefix followed by the name of a property of the options class (`MaterialTheme`, `MaterialSizeOptions`, `MaterialIconOptions`, `MaterialFormatOptions`, `MaterialElevationOptions` or `MaterialAnimationOptions`). For example, with the prefix `MaterialLight` the light theme's `Primary` color is read from the `MaterialLightPrimary` resource. Each method lets you specify, optionally, the `ResourceDictionary` file that contains the resources (all merged dictionaries are searched if it isn't provided) and the prefix of the resource keys.
```xml
<Color x:Key="MaterialLightPrimary">ForestGreen</Color>
<Color x:Key="MaterialDarkPrimary">LightGreen</Color>
<x:Double x:Key="MaterialSizeBodyMedium">18</x:Double>
```
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...
        options.ConfigureThemesFromResources("MyResources.xaml", "MaterialLight", "MaterialDark");
        ...
        options.ConfigureFontSizeFromResources("MyResources.xaml", "MaterialSize");
        ...
        options.ConfigureFontTrackingFromResources("MyResources.xaml", "MaterialTracking");
        ...
        options.ConfigureIconsFromResources("MyResources.xaml");
        ...
        options.ConfigureStringFormatFromResources("MyResources.xaml");
        ...
        options.ConfigureElevationFromResources("MyResources.xaml");
        ...
        options.ConfigureAnimationsFromResources("MyResources.xaml");
        ...
    });  
```

Configurations from resources are applied when you call `MaterialDesignControls.InitializeComponents()` in your `App`.

### Custom handlers
`MaterialButton`, `MaterialCheckBox`, `MaterialDatePicker`, `MaterialMultilineTextField`, `MaterialPicker`, `MaterialRadioButton`, `MaterialSlider`, `MaterialTextField` and `MaterialTimePicker` use their own handlers (`MaterialButtonHandler`, `MaterialCheckBoxHandler`, etc.). You can replace any of them with a handler that inherits from it, using the `configureHandlers` parameter:
```csharp
    .UseMaterialDesignControls(options => 
    {
        ...
    }, configureHandlers: handlers =>
    {
        handlers.AddHandler(typeof(MaterialTextField), typeof(MyTextFieldHandler));
    });

...

public class MyTextFieldHandler : MaterialTextFieldHandler
{
    ...
}
```

Each Material handler has its own `Mapper`, which chains the MAUI one. Mapper customizations made on it, such as `MaterialTextFieldHandler.Mapper.AppendToMapping(...)`, only apply to Material controls.


## Samples

Find more usages and samples on our [sample app](samples/HorusStudio.Maui.MaterialDesignControls.Sample).

## Release notes

Check out our progress [here](https://github.com/HorusSoftwareUY/Maui.MaterialDesignControls/releases).

## Developed by
<a href="https://horus.com.uy"><img src="resources/logo.png" width="200" alt="Horus"></a>


## Contributions
Contributions are welcome! If you find a bug or want a feature added, please report it.

If you want to contribute code, please file an issue, create a branch and open a pull request.

## License 
MIT License.
