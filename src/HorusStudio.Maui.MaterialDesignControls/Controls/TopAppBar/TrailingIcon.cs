using System.Windows.Input;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Defines an icon button displayed on the right side of a <see cref="MaterialTopAppBar">MaterialTopAppBar</see>, through its <see cref="MaterialTopAppBar.TrailingIcons">TrailingIcons</see> property.
    /// </summary>
    public class TrailingIcon : BindableObject
    {
        #region Bindable Properties

        /// <summary>
        /// The backing store for the <see cref="Icon">Icon</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconProperty = BindableProperty.Create(nameof(Icon), typeof(ImageSource), typeof(TrailingIcon), null);

        /// <summary>
        /// The backing store for the <see cref="Command">Command</see> bindable property.
        /// </summary>
        public static readonly BindableProperty CommandProperty = BindableProperty.Create(nameof(Command), typeof(ICommand), typeof(TrailingIcon), null);

        /// <summary>
        /// The backing store for the <see cref="IsBusy">IsBusy</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IsBusyProperty = BindableProperty.Create(nameof(IsBusy), typeof(bool), typeof(TrailingIcon), false);

        /// <summary>
        /// The backing store for the <see cref="IsVisible">IsVisible</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IsVisibleProperty = BindableProperty.Create(nameof(IsVisible), typeof(bool), typeof(TrailingIcon), true);

        /// <summary>
        /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(TrailingIcon), true);

        #endregion Bindable Properties

        #region Properties

        /// <summary>
        /// Gets or sets the icon of the trailing icon button.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ImageSource Icon
        {
            get => (ImageSource)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        /// <summary>
        /// Gets or sets the command to invoke when the trailing icon button is tapped.
        /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        /// <remarks>This property is used to associate a command with the trailing icon button. It's most often set in the MVVM pattern to bind callbacks back into the ViewModel.</remarks>
        public ICommand Command
        {
            get => (ICommand)GetValue(CommandProperty);
            set => SetValue(CommandProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the trailing icon button is in a busy state (for example, while its <see cref="Command">Command</see> is running).
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="false"/>
        /// </default>
        public bool IsBusy
        {
            get => (bool)GetValue(IsBusyProperty);
            set => SetValue(IsBusyProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the trailing icon button is visible.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="true"/>
        /// </default>
        public bool IsVisible
        {
            get => (bool)GetValue(IsVisibleProperty);
            set => SetValue(IsVisibleProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the trailing icon button is enabled.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="true"/>
        /// </default>
        public bool IsEnabled
        {
            get => (bool)GetValue(IsEnabledProperty);
            set => SetValue(IsEnabledProperty, value);
        }

#nullable enable
        internal int? Index { get; set; }
#nullable disable

        #endregion Properties
    }
}