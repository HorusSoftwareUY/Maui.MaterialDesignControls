using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HorusStudio.Maui.MaterialDesignControls.Converters;
using HorusStudio.Maui.MaterialDesignControls.Utils;

namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Defines <see cref="MaterialTopAppBar">MaterialTopAppBar</see> types.
    /// </summary>
    public enum MaterialTopAppBarType
    {
        /// <summary>Center-aligned headline.</summary>
        CenterAligned,
        /// <summary>Small, start-aligned headline next to the leading icon.</summary>
        Small,
        /// <summary>Medium headline below the leading icon.</summary>
        Medium,
        /// <summary>Large headline below the leading icon.</summary>
        Large
    }

    /// <summary>
    /// Top app bars display navigation, actions, and text at the top of a screen, and follow Material Design Guidelines. <see href="https://m3.material.io/components/top-app-bar/overview">See more</see>.
    /// </summary>
    /// <example>
    ///
    /// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialTopAppbar.gif</img>
    ///
    /// <h3>XAML sample</h3>
    /// <code>
    /// <xaml>
    /// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
    /// 
    /// &lt;material:MaterialTopAppBar
    ///     Headline="Large type"
    ///     Description="Description text"
    ///     LeadingIconCommand="{Binding LeadingIconTapCommand}"
    ///     LeadingIcon="ic_back_b.png"
    ///     ScrollViewName="scrollView"
    ///     Type="Large" /&gt;
    /// </xaml>
    /// </code>
    /// 
    /// <h3>C# sample</h3>
    /// <code>
    /// var topAppBar = new MaterialTopAppBar
    /// {
    ///     Headline = "Large type",
    ///     Description = "Description text",
    ///     LeadingIconCommand = LeadingIconTapCommand,
    ///     LeadingIcon = "ic_back_b.png",
    ///     ScrollViewName = "scrollView",
    ///     Type = MaterialTopAppBarType.Large
    /// };
    ///</code>
    ///
    /// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/TopAppBarPage.xaml)
    /// 
    /// </example>
    /// <todoList>
    /// * [iOS] The scroll animation lags because of the headline size change.
    /// * [iOS] When using <c>ScrollViewName</c> for the collapse/expand animation and setting a <c>Description</c> that wraps to more than one line, layout issues may occur. In this scenario, it's recommended to set <see cref="DescriptionLineBreakMode">DescriptionLineBreakMode</see> to <see cref="LineBreakMode.TailTruncation">LineBreakMode.TailTruncation</see>.
    /// </todoList>
    public class MaterialTopAppBar : Grid
    {
        #region Attributes

        private const MaterialTopAppBarType DefaultType = MaterialTopAppBarType.CenterAligned;
        private static readonly string? DefaultHeadline = null;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultHeadlineColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text };
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultHeadlineFontSize = _ => MaterialFontSize.HeadlineLarge;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultHeadlineFontFamily = _ => MaterialFontFamily.Default;
        private const FontAttributes DefaultHeadlineFontAttributes = FontAttributes.None;
        private static readonly Thickness DefaultHeadlineMarginAdjustment = default(Thickness);
        private static readonly string? DefaultDescription = null;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultDescriptionColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text };
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultDescriptionFontSize = _ => MaterialFontSize.BodyMedium;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultDescriptionFontFamily = _ => MaterialFontFamily.Default;
        private const FontAttributes DefaultDescriptionFontAttributes = FontAttributes.None;
        private static readonly Thickness DefaultDescriptionMarginAdjustment = new(DescriptionLateralMargin, 8, DescriptionLateralMargin, 16);
        private static readonly LineBreakMode DefaultDescriptionLineBreakMode = LineBreakMode.WordWrap;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultIconTintColorColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.OnSurfaceVariant, Dark = MaterialDarkTheme.OnSurfaceVariant };
        private static readonly ImageSource? DefaultLeadingIcon = null;
        private static readonly ICommand? DefaultLeadingIconCommand = null;
        private const bool DefaultLeadingIconIsBusy = false;
        private static readonly IList? DefaultTrailingIcons = null;
        private const double DefaultIconSize = 48.0;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultIconButtonTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;
        private static readonly Thickness DefaultIconPadding = new(12);
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultBusyIndicatorColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary };
        private const double DefaultBusyIndicatorSize = 24.0;
        private static readonly string? DefaultScrollViewName = null;
        private const int DefaultScrollViewAnimationLength = 250;
        private const double DescriptionLateralMargin = 10;
        private const int SmallRowHeight = 48;
        private const int MediumRowHeight = 106;
        private const int LargeRowHeight = 106;
        private const int SmallLabelLateralMargin = 48;
        private const int MediumLabelLateralMargin = 10;
        private const int LargeLabelLateralMargin = 10;
        
        private IList? _trailingIcons;

        #endregion Attributes

        #region Bindable Properties

        /// <summary>
        /// The backing store for the <see cref="Type">Type</see> bindable property.
        /// </summary>
        public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(MaterialTopAppBarType), typeof(MaterialTopAppBar), DefaultType, BindingMode.OneTime, propertyChanged: (bindable, oldValue, newValue) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                if (Enum.IsDefined(typeof(MaterialTopAppBarType), oldValue) &&
                    Enum.IsDefined(typeof(MaterialTopAppBarType), newValue) &&
                    (MaterialTopAppBarType)oldValue != (MaterialTopAppBarType)newValue)
                {
                    self.UpdateLayoutAfterTypeChanged((MaterialTopAppBarType)newValue);
                }
            }
        });

        /// <summary>
        /// The backing store for the <see cref="Headline">Headline</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineProperty = BindableProperty.Create(nameof(Headline), typeof(string), typeof(MaterialTopAppBar), defaultValue: DefaultHeadline, BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="HeadlineColor">HeadlineColor</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineColorProperty = BindableProperty.Create(nameof(HeadlineColor), typeof(Color), typeof(MaterialTopAppBar), defaultValueCreator: DefaultHeadlineColor, defaultBindingMode: BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="HeadlineFontSize">HeadlineFontSize</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineFontSizeProperty = BindableProperty.Create(nameof(HeadlineFontSize), typeof(double), typeof(MaterialTopAppBar), defaultValueCreator: DefaultHeadlineFontSize);

        /// <summary>
        /// The backing store for the <see cref="HeadlineFontFamily">HeadlineFontFamily</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineFontFamilyProperty = BindableProperty.Create(nameof(HeadlineFontFamily), typeof(string), typeof(MaterialTopAppBar), defaultValueCreator: DefaultHeadlineFontFamily);

        /// <summary>
        /// The backing store for the <see cref="HeadlineFontAttributes">HeadlineFontAttributes</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineFontAttributesProperty = BindableProperty.Create(nameof(HeadlineFontAttributes), typeof(FontAttributes), typeof(MaterialTopAppBar), defaultValue: DefaultHeadlineFontAttributes);

        /// <summary>
        /// The backing store for the <see cref="HeadlineMarginAdjustment">HeadlineMarginAdjustment</see> bindable property.
        /// </summary>
        public static readonly BindableProperty HeadlineMarginAdjustmentProperty = BindableProperty.Create(nameof(HeadlineMarginAdjustment), typeof(Thickness), typeof(MaterialTopAppBar), defaultValue: DefaultHeadlineMarginAdjustment, BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="Description">Description</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionProperty = BindableProperty.Create(nameof(Description), typeof(string), typeof(MaterialTopAppBar), defaultValue: DefaultDescription, BindingMode.OneWay, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetDescription();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="DescriptionColor">DescriptionColor</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionColorProperty = BindableProperty.Create(nameof(DescriptionColor), typeof(Color), typeof(MaterialTopAppBar), defaultValueCreator: DefaultDescriptionColor, defaultBindingMode: BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="DescriptionFontSize">DescriptionFontSize</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionFontSizeProperty = BindableProperty.Create(nameof(DescriptionFontSize), typeof(double), typeof(MaterialTopAppBar), defaultValueCreator: DefaultDescriptionFontSize);

        /// <summary>
        /// The backing store for the <see cref="DescriptionFontFamily">DescriptionFontFamily</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionFontFamilyProperty = BindableProperty.Create(nameof(DescriptionFontFamily), typeof(string), typeof(MaterialTopAppBar), defaultValueCreator: DefaultDescriptionFontFamily);

        /// <summary>
        /// The backing store for the <see cref="DescriptionFontAttributes">DescriptionFontAttributes</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionFontAttributesProperty = BindableProperty.Create(nameof(DescriptionFontAttributes), typeof(FontAttributes), typeof(MaterialTopAppBar), defaultValue: DefaultDescriptionFontAttributes);

        /// <summary>
        /// The backing store for the <see cref="DescriptionMarginAdjustment">DescriptionMarginAdjustment</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionMarginAdjustmentProperty = BindableProperty.Create(nameof(DescriptionMarginAdjustment), typeof(Thickness), typeof(MaterialTopAppBar), defaultValue: DefaultDescriptionMarginAdjustment, BindingMode.OneWay);
        
        /// <summary>
        /// The backing store for the <see cref="DescriptionLineBreakMode">DescriptionLineBreakMode</see> bindable property.
        /// </summary>
        public static readonly BindableProperty DescriptionLineBreakModeProperty = BindableProperty.Create(nameof(DescriptionLineBreakMode), typeof(LineBreakMode), typeof(MaterialTopAppBar), defaultValue: DefaultDescriptionLineBreakMode, defaultBindingMode: BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="LeadingIcon">LeadingIcon</see> bindable property.
        /// </summary>
        public static readonly BindableProperty LeadingIconProperty = BindableProperty.Create(nameof(LeadingIcon), typeof(ImageSource), typeof(MaterialTopAppBar), defaultValue: DefaultLeadingIcon, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetLeadingIcon();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="LeadingIconCommand">LeadingIconCommand</see> bindable property.
        /// </summary>
        public static readonly BindableProperty LeadingIconCommandProperty = BindableProperty.Create(nameof(LeadingIconCommand), typeof(ICommand), typeof(MaterialTopAppBar), defaultValue: DefaultLeadingIconCommand, BindingMode.OneWay, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetLeadingIconCommand();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="LeadingIconIsBusy">LeadingIconIsBusy</see> bindable property.
        /// </summary>
        public static readonly BindableProperty LeadingIconIsBusyProperty = BindableProperty.Create(nameof(LeadingIconIsBusy), typeof(bool), typeof(MaterialTopAppBar), defaultValue: DefaultLeadingIconIsBusy, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetLeadingIconIsBusy();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="IconTintColor">IconTintColor</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconTintColorProperty = BindableProperty.Create(nameof(IconTintColor), typeof(Color), typeof(MaterialTopAppBar), defaultValueCreator: DefaultIconTintColorColor, defaultBindingMode: BindingMode.OneWay);

        /// <summary>
        /// The backing store for the <see cref="TrailingIcons">TrailingIcons</see> bindable property.
        /// </summary>
        public static readonly BindableProperty TrailingIconsProperty = BindableProperty.Create(nameof(TrailingIcons), typeof(IList), typeof(MaterialTopAppBar), defaultValue: DefaultTrailingIcons, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetTrailingIcons();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="IconSize">IconSize</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconSizeProperty = BindableProperty.Create(nameof(IconSize), typeof(double), typeof(MaterialTopAppBar), defaultValue: DefaultIconSize);

        /// <summary>
        /// The backing store for the <see cref="IconPadding">IconPadding</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconPaddingProperty = BindableProperty.Create(nameof(IconPadding), typeof(Thickness), typeof(MaterialTopAppBar), defaultValue: DefaultIconPadding);

        /// <summary>
        /// The backing store for the <see cref="IconButtonTouchAnimationType">IconButtonTouchAnimationType</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconButtonTouchAnimationTypeProperty = BindableProperty.Create(nameof(IconButtonTouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialTopAppBar), defaultValueCreator: DefaultIconButtonTouchAnimationType);

        /// <summary>
        /// The backing store for the <see cref="IconButtonTouchAnimation">IconButtonTouchAnimation</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IconButtonTouchAnimationProperty = BindableProperty.Create(nameof(IconButtonTouchAnimation), typeof(ITouchAnimation), typeof(MaterialTopAppBar));

        /// <summary>
        /// The backing store for the <see cref="BusyIndicatorColor">BusyIndicatorColor</see> bindable property.
        /// </summary>
        public static readonly BindableProperty BusyIndicatorColorProperty = BindableProperty.Create(nameof(BusyIndicatorColor), typeof(Color), typeof(MaterialTopAppBar), defaultValueCreator: DefaultBusyIndicatorColor);

        /// <summary>
        /// The backing store for the <see cref="BusyIndicatorSize">BusyIndicatorSize</see> bindable property.
        /// </summary>
        public static readonly BindableProperty BusyIndicatorSizeProperty = BindableProperty.Create(nameof(BusyIndicatorSize), typeof(double), typeof(MaterialTopAppBar), defaultValue: DefaultBusyIndicatorSize, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialTopAppBar self)
            {
                self.SetBusyIndicatorSize();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="ScrollViewName">ScrollViewName</see> bindable property.
        /// </summary>
        public static readonly BindableProperty ScrollViewNameProperty = BindableProperty.Create(nameof(ScrollViewName), typeof(string), typeof(MaterialTopAppBar), defaultValue: DefaultScrollViewName, BindingMode.OneTime);

        /// <summary>
        /// The backing store for the <see cref="ScrollViewAnimationLength">ScrollViewAnimationLength</see> bindable property.
        /// </summary>
        public static readonly BindableProperty ScrollViewAnimationLengthProperty = BindableProperty.Create(nameof(ScrollViewAnimationLength), typeof(int), typeof(MaterialTopAppBar), defaultValue: DefaultScrollViewAnimationLength);
        
        /// <summary>
        /// The backing store for the <see cref="IsCollapsed">IsCollapsed</see> bindable property.
        /// </summary>
        public static readonly BindableProperty IsCollapsedProperty = BindableProperty.Create(nameof(IsCollapsed), typeof(bool), typeof(MaterialTopAppBar), defaultBindingMode: BindingMode.OneWayToSource, defaultValue: false);

        /// <summary>
        /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
        /// </summary>
        public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialTopAppBar), null);
        
        #endregion Bindable Properties

        #region Properties

        /// <summary>
        /// Gets or sets the top app bar <see cref="MaterialTopAppBarType">type</see>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialTopAppBarType.CenterAligned">MaterialTopAppBarType.CenterAligned</see>
        /// </default>
        /// <remarks>
        /// <para>CenterAligned: center-aligned headline.</para>
        /// <para>Small: small, start-aligned headline next to the leading icon.</para>
        /// <para>Medium: medium headline below the leading icon.</para>
        /// <para>Large: large headline below the leading icon.</para>
        /// </remarks>
        public MaterialTopAppBarType Type
        {
            get => (MaterialTopAppBarType)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        /// <summary>
        /// Gets or sets the headline text displayed on the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public string Headline
        {
            get => (string)GetValue(HeadlineProperty);
            set => SetValue(HeadlineProperty, value);
        }

        /// <summary>
        /// Gets or sets the <see cref="Color">color</see> for the headline text of the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
        /// </default>
        public Color HeadlineColor
        {
            get => (Color)GetValue(HeadlineColorProperty);
            set => SetValue(HeadlineColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the size of the font for the headline text of this top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontSize.HeadlineLarge">MaterialFontSize.HeadlineLarge</see> / Tablet: 44 - Phone: 32
        /// </default>
        /// <remarks>The <see cref="MaterialTopAppBarType.Medium">Medium</see> and <see cref="MaterialTopAppBarType.Large">Large</see> types set the headline size to <see cref="MaterialFontSize.HeadlineSmall">MaterialFontSize.HeadlineSmall</see> and <see cref="MaterialFontSize.HeadlineMedium">MaterialFontSize.HeadlineMedium</see>, respectively.</remarks>
        [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
        public double HeadlineFontSize
        {
            get => (double)GetValue(HeadlineFontSizeProperty);
            set => SetValue(HeadlineFontSizeProperty, value);
        }

        /// <summary>
        /// Gets or sets the font family for the headline text of this top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
        /// </default>
        public string HeadlineFontFamily
        {
            get => (string)GetValue(HeadlineFontFamilyProperty);
            set => SetValue(HeadlineFontFamilyProperty, value);
        }

        /// <summary>
        /// Gets or sets a value that indicates whether the font of this top app bar headline text is bold, italic, or neither.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="FontAttributes.None">FontAttributes.None</see>
        /// </default>
        public FontAttributes HeadlineFontAttributes
        {
            get => (FontAttributes)GetValue(HeadlineFontAttributesProperty);
            set => SetValue(HeadlineFontAttributesProperty, value);
        }

        /// <summary>
        /// Gets or sets an adjustment for the margins of the headline text.
        /// This is a bindable property.
        /// </summary>
        /// <remarks>Only the Top and Bottom values are applied; the Left and Right values of the <see cref="Thickness">Thickness</see> are ignored.</remarks>
        /// <default>
        /// <see cref="Thickness">default(Thickness)</see>
        /// </default>
        public Thickness HeadlineMarginAdjustment
        {
            get => (Thickness)GetValue(HeadlineMarginAdjustmentProperty);
            set => SetValue(HeadlineMarginAdjustmentProperty, value);
        }

        /// <summary>
        /// Gets or sets the description text displayed on the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public string Description
        {
            get => (string)GetValue(DescriptionProperty);
            set => SetValue(DescriptionProperty, value);
        }

        /// <summary>
        /// Gets or sets the <see cref="Color">color</see> for the description text of the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
        /// </default>
        public Color DescriptionColor
        {
            get => (Color)GetValue(DescriptionColorProperty);
            set => SetValue(DescriptionColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the size of the font for the description text of this top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontSize.BodyMedium">MaterialFontSize.BodyMedium</see> / Tablet: 17 - Phone: 14
        /// </default>
        [System.ComponentModel.TypeConverter(typeof(FontSizeConverter))]
        public double DescriptionFontSize
        {
            get => (double)GetValue(DescriptionFontSizeProperty);
            set => SetValue(DescriptionFontSizeProperty, value);
        }

        /// <summary>
        /// Gets or sets the font family for the description text of this top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
        /// </default>
        public string DescriptionFontFamily
        {
            get => (string)GetValue(DescriptionFontFamilyProperty);
            set => SetValue(DescriptionFontFamilyProperty, value);
        }

        /// <summary>
        /// Gets or sets a value that indicates whether the font of this top app bar description text is bold, italic, or neither.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="FontAttributes.None">FontAttributes.None</see>
        /// </default>
        public FontAttributes DescriptionFontAttributes
        {
            get => (FontAttributes)GetValue(DescriptionFontAttributesProperty);
            set => SetValue(DescriptionFontAttributesProperty, value);
        }

        /// <summary>
        /// Gets or sets an adjustment for the margins of the description text.
        /// This is a bindable property.
        /// </summary>
        /// <remarks>Only the Top and Bottom values are applied; the Left and Right values of the <see cref="Thickness">Thickness</see> are ignored.</remarks>
        /// <default>
        /// <see cref="Thickness">Thickness(10, 8, 10, 16)</see>
        /// </default>
        public Thickness DescriptionMarginAdjustment
        {
            get => (Thickness)GetValue(DescriptionMarginAdjustmentProperty);
            set => SetValue(DescriptionMarginAdjustmentProperty, value);
        }
        
        /// <summary>
        /// Gets or sets the line break mode for the description text of this top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="LineBreakMode.WordWrap">LineBreakMode.WordWrap</see>
        /// </default>
        public LineBreakMode DescriptionLineBreakMode
        {
            get => (LineBreakMode)GetValue(DescriptionLineBreakModeProperty);
            set => SetValue(DescriptionLineBreakModeProperty, value);
        }

        /// <summary>
        /// Gets or sets the icon of the button displayed on the left side of the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ImageSource LeadingIcon
        {
            get => (ImageSource)GetValue(LeadingIconProperty);
            set => SetValue(LeadingIconProperty, value);
        }

        /// <summary>
        /// Gets or sets the command to invoke when the leading icon button is tapped.
        /// The command runs only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>.
        /// This is a bindable property.
        /// </summary>
        /// <remarks>This property is used to associate a command with the leading icon button. It's most often set in the MVVM pattern to bind callbacks back into the ViewModel.</remarks>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ICommand LeadingIconCommand
        {
            get => (ICommand)GetValue(LeadingIconCommandProperty);
            set => SetValue(LeadingIconCommandProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the leading icon button is in a busy state (for example, while <see cref="LeadingIconCommand">LeadingIconCommand</see> is running).
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="false"/>
        /// </default>
        public bool LeadingIconIsBusy
        {
            get => (bool)GetValue(LeadingIconIsBusyProperty);
            set => SetValue(LeadingIconIsBusyProperty, value);
        }

        /// <summary>
        /// Gets or sets the list of <see cref="TrailingIcon">TrailingIcon</see> items displayed as icon buttons on the right side of the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <remarks>This property supports a maximum of 3 icon buttons; only the first 3 are displayed.</remarks>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public IList TrailingIcons
        {
            get => (IList)GetValue(TrailingIconsProperty);
            set => SetValue(TrailingIconsProperty, value);
        }

        /// <summary>
        /// Gets or sets the size of <see cref="MaterialTopAppBar.LeadingIcon">leading</see> and <see cref="MaterialTopAppBar.TrailingIcons">trailing</see> icons for the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// 48.0
        /// </default>
        public double IconSize
        {
            get => (double)GetValue(IconSizeProperty);
            set => SetValue(IconSizeProperty, value);
        }

        /// <summary>
        /// Gets or sets the padding of <see cref="MaterialTopAppBar.LeadingIcon">leading</see> and <see cref="MaterialTopAppBar.TrailingIcons">trailing</see> icons for the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="Thickness">Thickness(12)</see>
        /// </default>
        public Thickness IconPadding
        {
            get => (Thickness)GetValue(IconPaddingProperty);
            set => SetValue(IconPaddingProperty, value);
        }

        /// <summary>
        /// Gets or sets the tint color of <see cref="MaterialTopAppBar.LeadingIcon">leading</see> and <see cref="MaterialTopAppBar.TrailingIcons">trailing</see> icons for the top app bar.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// Light: <see cref="MaterialLightTheme.OnSurfaceVariant">MaterialLightTheme.OnSurfaceVariant</see> - Dark: <see cref="MaterialDarkTheme.OnSurfaceVariant">MaterialDarkTheme.OnSurfaceVariant</see>
        /// </default>
        public Color IconTintColor
        {
            get => (Color)GetValue(IconTintColorProperty);
            set => SetValue(IconTintColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the animation to be executed when the leading or a trailing icon button is touched.
        /// The animation runs when the icon button is pressed and reverts when it's released.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialAnimation.TouchAnimationType">MaterialAnimation.TouchAnimationType</see> (<see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see> unless configured)
        /// </default>
        public TouchAnimationTypes IconButtonTouchAnimationType
        {
            get => (TouchAnimationTypes)GetValue(IconButtonTouchAnimationTypeProperty);
            set => SetValue(IconButtonTouchAnimationTypeProperty, value);
        }

        /// <summary>
        /// Gets or sets a custom animation to be executed when the leading or a trailing icon button is touched.
        /// When set, it overrides <see cref="IconButtonTouchAnimationType">IconButtonTouchAnimationType</see>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public ITouchAnimation IconButtonTouchAnimation
        {
            get => (ITouchAnimation)GetValue(IconButtonTouchAnimationProperty);
            set => SetValue(IconButtonTouchAnimationProperty, value);
        }

        /// <summary>
        /// Gets or sets the <see cref="Color">color</see> for the busy indicators.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
        /// </default>
        public Color BusyIndicatorColor
        {
            get => (Color)GetValue(BusyIndicatorColorProperty);
            set => SetValue(BusyIndicatorColorProperty, value);
        }

        /// <summary>
        /// Gets or sets the size for the busy indicators.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// 24.0
        /// </default>
        public double BusyIndicatorSize
        {
            get => (double)GetValue(BusyIndicatorSizeProperty);
            set => SetValue(BusyIndicatorSizeProperty, value);
        }

        /// <summary>
        /// Gets or sets the name of the <see cref="ScrollView">ScrollView</see> element to which the top app bar will be linked to run collapse or expand animations depending on the user's scroll.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see langword="null"/>
        /// </default>
        public string ScrollViewName
        {
            get => (string)GetValue(ScrollViewNameProperty);
            set => SetValue(ScrollViewNameProperty, value);
        }

        /// <summary>
        /// Gets or sets the duration, in milliseconds, of the collapse or expand animation bound to the <see cref="ScrollView">ScrollView</see> element.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// 250
        /// </default>
        public int ScrollViewAnimationLength
        {
            get => (int)GetValue(ScrollViewAnimationLengthProperty);
            set => SetValue(ScrollViewAnimationLengthProperty, value);
        }
        
        /// <summary>
        /// Gets whether the top app bar is collapsed by the scroll of the <see cref="ScrollViewName">linked ScrollView</see>.
        /// This is a bindable property; its default binding mode is <see cref="BindingMode.OneWayToSource">OneWayToSource</see>.
        /// </summary>
        /// <default>
        /// <see langword="false"/>
        /// </default>
        public bool IsCollapsed
        {
            get => (bool)GetValue(IsCollapsedProperty);
            private set => SetValue(IsCollapsedProperty, value);
        }
        
        /// <summary>
        /// Gets or sets a value that allows the automation framework to find and interact with this element.
        /// This is a bindable property.
        /// </summary>
        /// <remarks>
        /// This value may only be set once on an element.
        /// 
        /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
        /// - The headline label uses the identifier "{AutomationId}_Headline".
        /// - The description label uses the identifier "{AutomationId}_Description".
        /// - The leading icon button uses the identifier "{AutomationId}_LeadingIcon".
        /// - The leading icon button's busy indicator uses the identifier "{AutomationId}_LeadingIconBusyIndicator".
        /// - Trailing icon buttons use the identifier "{AutomationId}_TrailingIcon_{index}".
        /// - Trailing icon buttons' busy indicators use the identifier "{AutomationId}_TrailingIconBusyIndicator_{index}".
        /// 
        /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
        /// </remarks>
        public new string AutomationId
        {
            get => (string)GetValue(AutomationIdProperty);
            set => SetValue(AutomationIdProperty, value);
        }

        #endregion Properties

        #region Layout

        private MaterialLabel? _headlineLabel = null!;
        private MaterialLabel _descriptionLabel = null!;
        private MaterialIconButton _leadingIconButton = null!;
        private MaterialProgressIndicator _leadingActivityIndicator = null!;
        private List<MaterialIconButton>? _trailingIconButtons = null!;
        private List<MaterialProgressIndicator>? _trailingActivityIndicators = null!;
        private ColumnDefinition? _secondTrailingColumnDefinition;
        private ColumnDefinition? _thirdTrailingColumnDefinition;

        #endregion Layout

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialTopAppBar">MaterialTopAppBar</see> class.
        /// </summary>
        public MaterialTopAppBar()
        {
            this.SetAppTheme(HeadlineColorProperty, ((AppThemeBindingExtension)DefaultHeadlineColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultHeadlineColor.Invoke(this)).Dark);
            this.SetAppTheme(IconTintColorProperty, ((AppThemeBindingExtension)DefaultIconTintColorColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultIconTintColorColor.Invoke(this)).Dark);
            this.SetAppTheme(DescriptionColorProperty, ((AppThemeBindingExtension)DefaultDescriptionColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultDescriptionColor.Invoke(this)).Dark);
            this.SetAppTheme(BusyIndicatorColorProperty, ((AppThemeBindingExtension)DefaultBusyIndicatorColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultBusyIndicatorColor.Invoke(this)).Dark);

            CreateLayout();
        }

        #endregion Constructors

        #region Methods

        private void CreateLayout()
        {
            TrailingIcons = new List<TrailingIcon>();

            VerticalOptions = LayoutOptions.Start;
            Padding = new Thickness(4, 8);
            RowSpacing = 0;
            ColumnSpacing = 0;

            RowDefinitions.Add(new RowDefinition { Height = SmallRowHeight });
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            ColumnDefinitions.Add(new ColumnDefinition { Width = SmallRowHeight });
            ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            ColumnDefinitions.Add(new ColumnDefinition { Width = SmallRowHeight });

            _headlineLabel = new MaterialLabel
            {
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                HeightRequest = SmallRowHeight,
                LineBreakMode = LineBreakMode.TailTruncation
            };
            _headlineLabel.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(Headline), source: this));
            _headlineLabel.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(HeadlineColor), source: this));
            _headlineLabel.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(HeadlineFontSize), source: this));
            _headlineLabel.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(HeadlineFontFamily), source: this));
            _headlineLabel.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(HeadlineFontAttributes), source: this));
            _headlineLabel.SetBinding(MaterialLabel.MarginProperty, new Binding(nameof(HeadlineMarginAdjustment), source: this));
            _headlineLabel.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "Headline"));
            this.Add(_headlineLabel, 0);
            Grid.SetColumnSpan(_headlineLabel, 3);

            _descriptionLabel = new MaterialLabel
            {
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center,
                LineBreakMode = LineBreakMode.WordWrap,
                IsVisible = false
            };
            _descriptionLabel.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(DescriptionColor), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(DescriptionFontSize), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(DescriptionFontFamily), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(DescriptionFontAttributes), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.MarginProperty, new Binding(nameof(DescriptionMarginAdjustment), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.LineBreakModeProperty, new Binding(nameof(DescriptionLineBreakMode), source: this));
            _descriptionLabel.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "Description"));
            this.Add(_descriptionLabel, 0, 1);
            Grid.SetColumnSpan(_descriptionLabel, 3);

            _leadingIconButton = new MaterialIconButton
            {
                VerticalOptions = LayoutOptions.Center,
                HorizontalOptions = LayoutOptions.Center,
                IsVisible = false
            };
            _leadingIconButton.SetBinding(MaterialIconButton.WidthRequestProperty, new Binding(nameof(IconSize), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.HeightRequestProperty, new Binding(nameof(IconSize), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.TouchAnimationTypeProperty, new Binding(nameof(IconButtonTouchAnimationType), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.TouchAnimationProperty, new Binding(nameof(IconButtonTouchAnimation), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.PaddingProperty, new Binding(nameof(IconPadding), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.IconTintColorProperty, new Binding(nameof(IconTintColor), source: this));
            _leadingIconButton.SetBinding(MaterialIconButton.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "LeadingIcon"));

            this.Add(_leadingIconButton, 0);

            var busyIndicatorMargin = GetBusyIndicatorMargin();

            _leadingActivityIndicator = new MaterialProgressIndicator
            {
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
                WidthRequest = BusyIndicatorSize,
                HeightRequest = BusyIndicatorSize,
                Margin = busyIndicatorMargin,
                IsVisible = false
            };
            _leadingActivityIndicator.SetBinding(MaterialProgressIndicator.IndicatorColorProperty, new Binding(nameof(BusyIndicatorColor), source: this));
            _leadingActivityIndicator.SetBinding(MaterialProgressIndicator.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: "LeadingIconBusyIndicator"));
            this.Add(_leadingActivityIndicator, 0);

            UpdateLayoutAfterTypeChanged(Type);
        }

        private void UpdateLayoutAfterTypeChanged(MaterialTopAppBarType type)
        {
            if (_headlineLabel is null)
            {
                // Layout not created yet
                return;
            }

            switch (type)
            {
                case MaterialTopAppBarType.Small:
                    _leadingIconButton.VerticalOptions = LayoutOptions.Center;
                    _leadingActivityIndicator.VerticalOptions = LayoutOptions.Center;

                    if (_trailingIconButtons != null)
                    {
                        foreach (var trailingIconButton in _trailingIconButtons)
                        {
                            trailingIconButton.VerticalOptions = LayoutOptions.Center;
                        }
                    }

                    if (_trailingActivityIndicators != null)
                    {
                        foreach (var trailingActivityIndicator in _trailingActivityIndicators)
                        {
                            trailingActivityIndicator.VerticalOptions = LayoutOptions.Center;
                        }
                    }

                    _headlineLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _headlineLabel.Margin = new Thickness(SmallLabelLateralMargin, HeadlineMarginAdjustment.Top, SmallLabelLateralMargin, HeadlineMarginAdjustment.Bottom);
                    _descriptionLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _descriptionLabel.Margin = new Thickness(DescriptionLateralMargin, DescriptionMarginAdjustment.Top, DescriptionLateralMargin, DescriptionMarginAdjustment.Bottom);
                    break;
                case MaterialTopAppBarType.Medium:
                    _leadingIconButton.VerticalOptions = LayoutOptions.Start;
                    _leadingActivityIndicator.VerticalOptions = LayoutOptions.Start;

                    if (_trailingIconButtons != null)
                    {
                        foreach (var trailingIconButton in _trailingIconButtons)
                        {
                            trailingIconButton.VerticalOptions = LayoutOptions.Start;
                        }
                    }

                    if (_trailingActivityIndicators != null)
                    {
                        foreach (var trailingActivityIndicator in _trailingActivityIndicators)
                        {
                            trailingActivityIndicator.VerticalOptions = LayoutOptions.Start;
                        }
                    }

                    _headlineLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _headlineLabel.VerticalOptions = LayoutOptions.End;
                    _headlineLabel.Margin = new Thickness(MediumLabelLateralMargin, HeadlineMarginAdjustment.Top, MediumLabelLateralMargin, HeadlineMarginAdjustment.Bottom);
                    _headlineLabel.FontSize = MaterialFontSize.HeadlineSmall;
                    RowDefinitions[0].Height = new GridLength(MediumRowHeight);
                    _descriptionLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _descriptionLabel.Margin = new Thickness(DescriptionLateralMargin, DescriptionMarginAdjustment.Top, DescriptionLateralMargin, DescriptionMarginAdjustment.Bottom);
                    break;
                case MaterialTopAppBarType.Large:
                    _leadingIconButton.VerticalOptions = LayoutOptions.Start;
                    _leadingActivityIndicator.VerticalOptions = LayoutOptions.Start;

                    if (_trailingIconButtons != null)
                    {
                        foreach (var trailingIconButton in _trailingIconButtons)
                        {
                            trailingIconButton.VerticalOptions = LayoutOptions.Start;
                        }
                    }

                    if (_trailingActivityIndicators != null)
                    {
                        foreach (var trailingActivityIndicator in _trailingActivityIndicators)
                        {
                            trailingActivityIndicator.VerticalOptions = LayoutOptions.Start;
                        }
                    }

                    _headlineLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _headlineLabel.VerticalOptions = LayoutOptions.End;
                    _headlineLabel.Margin = new Thickness(LargeLabelLateralMargin, HeadlineMarginAdjustment.Top, LargeLabelLateralMargin, HeadlineMarginAdjustment.Bottom);
                    _headlineLabel.FontSize = MaterialFontSize.HeadlineMedium;
                    RowDefinitions[0].Height = new GridLength(LargeRowHeight);
                    _descriptionLabel.HorizontalTextAlignment = TextAlignment.Start;
                    _descriptionLabel.Margin = new Thickness(DescriptionLateralMargin, DescriptionMarginAdjustment.Top, DescriptionLateralMargin, DescriptionMarginAdjustment.Bottom);
                    break;
            }
        }

        private void SetDescription()
        {
            _descriptionLabel.IsVisible = !string.IsNullOrEmpty(Description);
            _descriptionLabel.Text = Description;
        }

        private void SetLeadingIconCommand()
        {
            _leadingIconButton.Command = LeadingIconCommand;
            _leadingIconButton.IsVisible = LeadingIcon is { IsEmpty: false };
        }

        private void SetLeadingIcon()
        {
            _leadingIconButton.ImageSource = LeadingIcon;
            _leadingIconButton.IsVisible = LeadingIcon is { IsEmpty: false };
        }

        private void SetLeadingIconIsBusy()
        {
            if (LeadingIconIsBusy)
            {
                _leadingActivityIndicator.IsVisible = true;
                _leadingIconButton.IsVisible = false;
            }
            else
            {
                _leadingActivityIndicator.IsVisible = false;
                _leadingIconButton.IsVisible = true;
            }
        }

        private void SetBusyIndicatorSize()
        {
            var busyIndicatorMargin = GetBusyIndicatorMargin();
            _leadingActivityIndicator.Margin = busyIndicatorMargin;
            _leadingActivityIndicator.WidthRequest = BusyIndicatorSize;
            _leadingActivityIndicator.HeightRequest = BusyIndicatorSize;

            if (_trailingActivityIndicators != null)
            {
                foreach (var trailingActivityIndicator in _trailingActivityIndicators)
                {
                    trailingActivityIndicator.Margin = busyIndicatorMargin;
                    trailingActivityIndicator.WidthRequest = BusyIndicatorSize;
                    trailingActivityIndicator.HeightRequest = BusyIndicatorSize;
                }
            }
        }

        private Thickness GetBusyIndicatorMargin()
        {
            return BusyIndicatorSize < SmallRowHeight ?
                new Thickness((SmallRowHeight - BusyIndicatorSize) / 2) :
                new Thickness(0);
        }
        
        /// <inheritdoc />
        protected override void OnBindingContextChanged()
        {
            base.OnBindingContextChanged();

            SetBindingContextToTrailingIcons();
        }

        private void SetBindingContextToTrailingIcons()
        {
            if (TrailingIcons != null)
            {
                foreach (var item in TrailingIcons)
                {
                    if (item is TrailingIcon trailingIcon)
                    {
                        trailingIcon.BindingContext = this.BindingContext;
                    }
                }
            }
        }

        private void SetTrailingIcons()
        {
            RemoveTrailingIcons();

            _trailingIcons = TrailingIcons;

            if (TrailingIcons != null && TrailingIcons.Count > 0)
            {
                _trailingIconButtons = new List<MaterialIconButton>();
                _trailingActivityIndicators = new List<MaterialProgressIndicator>();

                SetBindingContextToTrailingIcons();

                if (Type == MaterialTopAppBarType.CenterAligned)
                {
                    if (TrailingIcons.Count > 1)
                    {
                        Logger.Debug("CenterAligned type only allows one TrailingIcon, only the first icon button will be displayed");
                    }

                    if (TrailingIcons[0] is TrailingIcon trailingIcon)
                    {
                        AddTrailingIcon(trailingIcon, 0);
                    }

                    Grid.SetColumnSpan(_headlineLabel, 3);
                    Grid.SetColumnSpan(_descriptionLabel, 3);
                }
                else
                {
                    if (TrailingIcons.Count > 3)
                    {
                        Logger.Debug("TrailingIcons supports a maximum of 3 icon buttons, only the 3 first icons button will be displayed");
                    }

                    if (TrailingIcons.Count == 3)
                    {
                        _secondTrailingColumnDefinition = new ColumnDefinition { Width = SmallRowHeight };
                        ColumnDefinitions.Add(_secondTrailingColumnDefinition);
                        _thirdTrailingColumnDefinition = new ColumnDefinition { Width = SmallRowHeight };
                        ColumnDefinitions.Add(_thirdTrailingColumnDefinition);

                        Grid.SetColumnSpan(_headlineLabel, 5);
                        Grid.SetColumnSpan(_descriptionLabel, 5);
                    }
                    else if (TrailingIcons.Count == 2)
                    {
                        _secondTrailingColumnDefinition = new ColumnDefinition { Width = SmallRowHeight };
                        ColumnDefinitions.Add(_secondTrailingColumnDefinition);

                        Grid.SetColumnSpan(_headlineLabel, 4);
                        Grid.SetColumnSpan(_descriptionLabel, 4);
                    }
                    else
                    {
                        Grid.SetColumnSpan(_headlineLabel, 3);
                        Grid.SetColumnSpan(_descriptionLabel, 3);
                    }

                    var trailingIconIndex = 0;
                    foreach (var item in TrailingIcons)
                    {
                        if (item is TrailingIcon trailingIcon)
                        {
                            AddTrailingIcon(trailingIcon, trailingIconIndex);
                            trailingIconIndex += 1;
                        }
                    }
                }
            }
            else if (_headlineLabel != null)
            {
                Grid.SetColumnSpan(_headlineLabel, 3);
                Grid.SetColumnSpan(_descriptionLabel, 3);
            }
        }

        private void AddTrailingIcon(TrailingIcon trailingIcon, int trailingIconIndex)
        {
            if (trailingIcon == null || _trailingIconButtons == null || _trailingActivityIndicators == null)
            {
                return;
            }

            trailingIcon.Index = trailingIconIndex;

            var trailingIconButtonsVerticalOptions = LayoutOptions.Center;

            if (Type == MaterialTopAppBarType.Medium
                || Type == MaterialTopAppBarType.Large)
            {
                trailingIconButtonsVerticalOptions = LayoutOptions.Start;
            }

            var trailingIconButton = new MaterialIconButton
            {
                ImageSource = trailingIcon.Icon,
                Command = trailingIcon.Command,
                IsBusy = trailingIcon.IsBusy,
                VerticalOptions = trailingIconButtonsVerticalOptions,
                HorizontalOptions = LayoutOptions.Center,
                IsVisible = true
            };
            trailingIconButton.SetBinding(MaterialIconButton.WidthRequestProperty, new Binding(nameof(IconSize), source: this));
            trailingIconButton.SetBinding(MaterialIconButton.HeightRequestProperty, new Binding(nameof(IconSize), source: this));
            trailingIconButton.SetBinding(MaterialIconButton.TouchAnimationTypeProperty, new Binding(nameof(IconButtonTouchAnimationType), source: this));
            trailingIconButton.SetBinding(MaterialIconButton.TouchAnimationProperty, new Binding(nameof(IconButtonTouchAnimation), source: this));
            trailingIconButton.SetBinding(MaterialIconButton.PaddingProperty, new Binding(nameof(IconPadding), source: this));
            trailingIconButton.SetBinding(MaterialIconButton.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: $"TrailingIcon_{trailingIconIndex}"));
            _trailingIconButtons.Add(trailingIconButton);
            this.Add(trailingIconButton, trailingIconIndex + 2);

            var busyIndicatorMargin = GetBusyIndicatorMargin();
            var activityIndicatorTrailing = new MaterialProgressIndicator
            {
                VerticalOptions = trailingIconButtonsVerticalOptions,
                HorizontalOptions = LayoutOptions.Center,
                WidthRequest = BusyIndicatorSize,
                HeightRequest = BusyIndicatorSize,
                Margin = busyIndicatorMargin,
                IsVisible = false
            };
            activityIndicatorTrailing.SetBinding(MaterialProgressIndicator.IndicatorColorProperty, new Binding(nameof(BusyIndicatorColor), source: this));
            activityIndicatorTrailing.SetBinding(MaterialProgressIndicator.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: $"TrailingIconBusyIndicator_{trailingIconIndex}"));
            _trailingActivityIndicators.Add(activityIndicatorTrailing);
            this.Add(activityIndicatorTrailing, trailingIconIndex + 2);

            trailingIcon.PropertyChanged += TrailingIcon_PropertyChanged;
        }

        private void TrailingIcon_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (_trailingIconButtons == null || _trailingActivityIndicators == null)
            {
                return;
            }
            
            if (sender is TrailingIcon trailingIcon
                && trailingIcon.Index.HasValue)
            {
                if (e.PropertyName == TrailingIcon.IsBusyProperty.PropertyName)
                {
                    if (trailingIcon.IsBusy)
                    {
                        _trailingActivityIndicators[trailingIcon.Index.Value].IsVisible = true;
                        _trailingIconButtons[trailingIcon.Index.Value].IsVisible = false;
                    }
                    else
                    {
                        _trailingActivityIndicators[trailingIcon.Index.Value].IsVisible = false;
                        _trailingIconButtons[trailingIcon.Index.Value].IsVisible = true;
                    }
                }
                else if (e.PropertyName == TrailingIcon.IsVisibleProperty.PropertyName)
                {
                    _trailingIconButtons[trailingIcon.Index.Value].IsVisible = trailingIcon.IsVisible;
                }
                else if (e.PropertyName == TrailingIcon.IsEnabledProperty.PropertyName)
                {
                    _trailingIconButtons[trailingIcon.Index.Value].IsEnabled = trailingIcon.IsEnabled;
                }
            }
        }

        private void RemoveTrailingIcons()
        {
            if (_trailingIconButtons != null)
            {
                foreach (var trailingIconButton in _trailingIconButtons)
                {
                    this.Remove(trailingIconButton);
                }
            }

            _trailingIconButtons = null;

            if (_trailingActivityIndicators != null)
            {
                foreach (var trailingActivityIndicator in _trailingActivityIndicators)
                {
                    this.Remove(trailingActivityIndicator);
                }
            }

            _trailingActivityIndicators = null;

            if (_secondTrailingColumnDefinition != null)
            {
                ColumnDefinitions.Remove(_secondTrailingColumnDefinition);
            }

            _secondTrailingColumnDefinition = null;

            if (_thirdTrailingColumnDefinition != null)
            {
                ColumnDefinitions.Remove(_thirdTrailingColumnDefinition);
            }

            _thirdTrailingColumnDefinition = null;

            if (_trailingIcons != null)
            {
                foreach (var item in _trailingIcons)
                {
                    if (item is TrailingIcon trailingIcon)
                    {
                        trailingIcon.PropertyChanged -= TrailingIcon_PropertyChanged;
                    }
                }
            }
        }

        /// <inheritdoc />
        protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            if (propertyName == nameof(Window)
                && Window != null)
            {
                // Window property is setted with a value when the view is appearing

                if (!string.IsNullOrEmpty(ScrollViewName)
                        && (Type == MaterialTopAppBarType.Medium || Type == MaterialTopAppBarType.Large))
                {
                    SetScrollViewAnimation();
                }

                if (TrailingIcons != null
                    && (_trailingIconButtons == null || !_trailingIconButtons.Any()))
                {
                    SetTrailingIcons();
                }
            }

            base.OnPropertyChanged(propertyName);
        }

        private void SetScrollViewAnimation()
        {
            try
            {
                var viewByName = Parent.FindByName(ScrollViewName);
                if (viewByName != null && viewByName is ScrollView scrollView)
                {
                    int maxHeight = Type == MaterialTopAppBarType.Large ? LargeRowHeight : MediumRowHeight;
                    int minHeight = SmallRowHeight;

                    double minFontSize = Type == MaterialTopAppBarType.Large ? MaterialFontSize.HeadlineMedium : MaterialFontSize.HeadlineSmall;
                    double maxFontSize = HeadlineFontSize;

                    int maxLabelLateralMargin = Type == MaterialTopAppBarType.Large ? LargeLabelLateralMargin : MediumLabelLateralMargin;
                    int minLabelLateralMargin = SmallLabelLateralMargin;

                    scrollView.Scrolled += (_, e) =>
                    {
                        ScrollAnimation(e.ScrollY, maxHeight, minHeight, maxFontSize, minFontSize, maxLabelLateralMargin, minLabelLateralMargin);
                    };
                }
                else
                    Logger.Debug($"The view with name '{ScrollViewName}' wasn't found or it isn't a ScrollView");
            }
            catch (Exception ex)
            {
                Logger.LogException(ex, this);
            }
        }

        private void ScrollAnimation(double scrollY, int maxHeight, int minHeight, double maxFontSize, double minFontSize, int maxLabelLateralMargin, int minLabelLateralMargin)
        {
            if (IsCollapsed && scrollY <= 0)
            {
                ExpandTopAppBar(maxHeight, minHeight, maxFontSize, minFontSize, maxLabelLateralMargin, minLabelLateralMargin);
            }
            else if (!IsCollapsed && scrollY >= 70)
            {
                CollapseTopAppBar(maxHeight, minHeight, maxFontSize, minFontSize, maxLabelLateralMargin, minLabelLateralMargin);
            }
        }

        private void ExpandTopAppBar(int maxHeight, int minHeight, double maxFontSize, double minFontSize, int maxLabelLateralMargin, int minLabelLateralMargin)
        {
            IsCollapsed = false;

            if (TrailingIcons != null)
            {
                if (TrailingIcons.Count == 3)
                {
                    Grid.SetColumnSpan(_headlineLabel, 5);
                }
                else if (TrailingIcons.Count == 2)
                {
                    Grid.SetColumnSpan(_headlineLabel, 4);
                }
            }

            var animationManager = Application.Current?.Handler?.MauiContext?.Services.GetService<Microsoft.Maui.Animations.IAnimationManager>();
            if (animationManager is null || _headlineLabel is null) return;
            
            var mainAnimation = new Animation();
            mainAnimation.Add(0, 1, new Animation(v => RowDefinitions[0].Height = new GridLength(v), minHeight, maxHeight, Easing.Linear));
            mainAnimation.Add(0, 1, new Animation(v => _headlineLabel.FontSize = v, minFontSize, maxFontSize, Easing.Linear));
            mainAnimation.Add(0, 1, new Animation(v => _headlineLabel.Margin = new Thickness(v, HeadlineMarginAdjustment.Top, v, HeadlineMarginAdjustment.Bottom), minLabelLateralMargin, maxLabelLateralMargin, Easing.SinIn));
            mainAnimation.Commit(this, $"{nameof(MaterialTopAppBar)}{Id}", 16, (uint)ScrollViewAnimationLength);
        }

        private void CollapseTopAppBar(int maxHeight, int minHeight, double maxFontSize, double minFontSize, int maxLabelLateralMargin, int minLabelLateralMargin)
        {
            IsCollapsed = true;

            if (TrailingIcons != null)
            {
                Grid.SetColumnSpan(_headlineLabel, 3);
            }

            var animationManager = Application.Current?.Handler?.MauiContext?.Services.GetService<Microsoft.Maui.Animations.IAnimationManager>();
            if (animationManager is null || _headlineLabel is null) return;
            
            var mainAnimation = new Animation();
            mainAnimation.Add(0, 1, new Animation(v => RowDefinitions[0].Height = new GridLength(v), maxHeight, minHeight, Easing.Linear));
            mainAnimation.Add(0, 1, new Animation(v => _headlineLabel.FontSize = v, maxFontSize, minFontSize, Easing.Linear));
            mainAnimation.Add(0, 1, new Animation(v => _headlineLabel.Margin = new Thickness(v, HeadlineMarginAdjustment.Top, v, HeadlineMarginAdjustment.Bottom), maxLabelLateralMargin, minLabelLateralMargin, Easing.SinOut));
            mainAnimation.Commit(this, $"{nameof(MaterialTopAppBar)}{Id}", 16, (uint)ScrollViewAnimationLength);
        }

        #endregion Methods
    }
}