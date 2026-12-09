# TrailingIcon

Defines an icon button displayed on the right side of a MaterialTopAppBar, through its TrailingIcons property.

Namespace: HorusStudio.Maui.MaterialDesignControls

Inherits from: TrailingIcon → [BindableObject](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.bindableobject)

<br>

## Properties

### <a id="properties-command"/>**Command**

Gets or sets the command to invoke when the trailing icon button is tapped.
 The command runs only when ICommand.CanExecute returns true.
 This is a bindable property.

Property type: ICommand<br>

Default value: null

Remarks: This property is used to associate a command with the trailing icon button. It's most often set in the MVVM pattern to bind callbacks back into the ViewModel.

<br>

### <a id="properties-icon"/>**Icon**

Gets or sets the icon of the trailing icon button.
 This is a bindable property.

Property type: [ImageSource](https://learn.microsoft.com/en-us/dotnet/api/microsoft.maui.controls.imagesource)<br>

Default value: null

<br>

### <a id="properties-isbusy"/>**IsBusy**

Gets or sets whether the trailing icon button is in a busy state (for example, while its Command is running).
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: false

<br>

### <a id="properties-isenabled"/>**IsEnabled**

Gets or sets whether the trailing icon button is enabled.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>

### <a id="properties-isvisible"/>**IsVisible**

Gets or sets whether the trailing icon button is visible.
 This is a bindable property.

Property type: [Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean)<br>

Default value: true

<br>
