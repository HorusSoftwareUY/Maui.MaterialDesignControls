using HorusStudio.Maui.MaterialDesignControls.Converters;
using Microsoft.Maui.Controls.Shapes;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Path = Microsoft.Maui.Controls.Shapes.Path;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Ratings provide insight regarding others' opinions and experiences, and can allow the user to submit a rating of their own.
/// </summary>
/// <example>
///
/// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialRating.jpg</img>
///
/// <h3>XAML sample</h3>
/// <code>
/// <xaml>
/// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
/// 
/// &lt;material:MaterialRating
///         Label="How do you rate....?"
///         Value="1"/&gt;
/// </xaml>
/// </code>
///
/// <h3>C# sample</h3>
/// <code>
/// var rating = new MaterialRating()
/// {
///     Label = "How do you rate....?",
///     Value = 1
/// };
/// </code>
///
/// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/RatingPage.xaml)
/// 
/// </example>
public class MaterialRating : ContentView
{
    #region Attributes

    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text };
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultStrokeColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Primary, Dark = MaterialDarkTheme.Primary };
    private const double DefaultStrokeThickness = 2.0;
    private const int DefaultItemsSize = 5;
    private const int DefaultItemsPerRow = 5;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultCharacterSpacing = _ => MaterialFontTracking.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontSize = _ => MaterialFontSize.BodyLarge;
    private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTouchAnimationType = _ => MaterialAnimation.TouchAnimationType;

    #endregion Attributes

    #region Layout

    private readonly Grid _containerLayout;

    #endregion Layout

    #region Bindable Properties

    /// <summary>
    /// The backing store for the <see cref="Label">Label</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(nameof(Label), typeof(string), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="LabelColor">LabelColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelColorProperty = BindableProperty.Create(nameof(LabelColor), typeof(Color), typeof(MaterialRating), defaultValueCreator: DefaultTextColor);

    /// <summary>
    /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialRating), defaultValueCreator: DefaultFontFamily);
    
    /// <summary>
    /// The backing store for the <see cref="CharacterSpacing">CharacterSpacing</see> bindable property.
    /// </summary>
    public static readonly BindableProperty CharacterSpacingProperty = BindableProperty.Create(nameof(CharacterSpacing), typeof(double), typeof(MaterialRating), defaultValueCreator: DefaultCharacterSpacing);

    /// <summary>
    /// The backing store for the <see cref="FontAttributes">FontAttributes</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAttributesProperty = BindableProperty.Create(nameof(FontAttributes), typeof(FontAttributes), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="FontAutoScalingEnabled">FontAutoScalingEnabled</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontAutoScalingEnabledProperty = BindableProperty.Create(nameof(FontAutoScalingEnabled), typeof(bool), typeof(MaterialRating), defaultValue: true);

    /// <summary>
    /// The backing store for the <see cref="FontSize">FontSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty FontSizeProperty = BindableProperty.Create(nameof(FontSize), typeof(double), typeof(MaterialRating), defaultValueCreator: DefaultFontSize);

    /// <summary>
    /// The backing store for the <see cref="LabelTransform">LabelTransform</see> bindable property.
    /// </summary>
    public static readonly BindableProperty LabelTransformProperty = BindableProperty.Create(nameof(LabelTransform), typeof(TextTransform), typeof(MaterialRating), defaultValue: TextTransform.Default);

    /// <summary>
    /// The backing store for the <see cref="IsEnabled">IsEnabled</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty IsEnabledProperty = BindableProperty.Create(nameof(IsEnabled), typeof(bool), typeof(MaterialRating), defaultValue: true, defaultBindingMode: BindingMode.TwoWay, propertyChanged: (bindable, _, newValue) =>
    {
        if (bindable is MaterialRating self && newValue is bool)
        {
            self.ChangeVisualState();
            if(self._containerLayout is not null)
            {
                self.SetGridContent();
            }
        }
    });

    /// <summary>
    /// The backing store for the <see cref="TouchAnimationType">TouchAnimationType</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationTypeProperty = BindableProperty.Create(nameof(TouchAnimationType), typeof(TouchAnimationTypes), typeof(MaterialRating), defaultValueCreator: DefaultTouchAnimationType);

    /// <summary>
    /// The backing store for the <see cref="TouchAnimation">TouchAnimation</see> bindable property.
    /// </summary>
    public static readonly BindableProperty TouchAnimationProperty = BindableProperty.Create(nameof(TouchAnimation), typeof(ITouchAnimation), typeof(MaterialRating));

    /// <summary>
    /// The backing store for the <see cref="StrokeColor">StrokeColor</see> bindable property.
    /// </summary>
    public static readonly BindableProperty StrokeColorProperty = BindableProperty.Create(nameof(StrokeColor), typeof(Color), typeof(MaterialRating), defaultValueCreator: DefaultStrokeColor);

    /// <summary>
    /// The backing store for the <see cref="StrokeThickness">StrokeThickness</see> bindable property.
    /// </summary>
    public static readonly BindableProperty StrokeThicknessProperty = BindableProperty.Create(nameof(StrokeThickness), typeof(double), typeof(MaterialRating), defaultValue: DefaultStrokeThickness);

    /// <summary>
    /// The backing store for the <see cref="SelectedIconSource">SelectedIconSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SelectedIconSourceProperty = BindableProperty.Create(nameof(SelectedIconSource), typeof(ImageSource), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="UnselectedIconSource">UnselectedIconSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty UnselectedIconSourceProperty = BindableProperty.Create(nameof(UnselectedIconSource), typeof(ImageSource), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="SelectedIconsSource">SelectedIconsSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty SelectedIconsSourceProperty = BindableProperty.Create(nameof(SelectedIconsSource), typeof(IEnumerable<ImageSource>), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="UnselectedIconsSource">UnselectedIconsSource</see> bindable property.
    /// </summary>
    public static readonly BindableProperty UnselectedIconsSourceProperty = BindableProperty.Create(nameof(UnselectedIconsSource), typeof(IEnumerable<ImageSource>), typeof(MaterialRating), defaultValue: null);

    /// <summary>
    /// The backing store for the <see cref="ItemsSize">ItemsSize</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ItemsSizeProperty = BindableProperty.Create(nameof(ItemsSize), typeof(int), typeof(MaterialRating), defaultValue: DefaultItemsSize);

    /// <summary>
    /// The backing store for the <see cref="ItemsPerRow">ItemsPerRow</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ItemsPerRowProperty = BindableProperty.Create(nameof(ItemsPerRow), typeof(int), typeof(MaterialRating), defaultValue: DefaultItemsPerRow);

    /// <summary>
    /// The backing store for the <see cref="Value">Value</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(nameof(Value), typeof(int), typeof(MaterialRating), defaultBindingMode: BindingMode.TwoWay, defaultValue: 0, propertyChanged: (bindableObject, _, newValue) =>
    {
        if (bindableObject is MaterialRating self)
        {
            self.OnValuePropertyChanged(self, newValue);
        }
    });

    /// <summary>
    /// The backing store for the <see cref="ValueChangedCommand">ValueChangedCommand</see> bindable property.
    /// </summary>
    public static readonly BindableProperty ValueChangedCommandProperty = BindableProperty.Create(nameof(ValueChangedCommand), typeof(ICommand), typeof(MaterialRating));

    /// <summary>
    /// The backing store for the <see cref="AutomationId">AutomationId</see> bindable property.
    /// </summary>
    public new static readonly BindableProperty AutomationIdProperty = BindableProperty.Create(nameof(AutomationId), typeof(string), typeof(MaterialRating), null);
    
    #endregion Bindable Properties

    #region Properties

    /// <summary>
    /// Gets or sets the label text.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public string Label
    {
        get => (string)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>
    /// Gets or sets the <see cref="Color">color</see> for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
    /// </default>
    public Color LabelColor
    {
        get => (Color)GetValue(LabelColorProperty);
        set => SetValue(LabelColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the font family for the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
    /// </default>
    public string FontFamily
    {
        get => (string)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    /// <summary>
    /// Gets or sets the spacing between characters of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontTracking.BodyLarge">MaterialFontTracking.BodyLarge</see>
    /// </default>
    public double CharacterSpacing
    {
        get => (double)GetValue(CharacterSpacingProperty);
        set => SetValue(CharacterSpacingProperty, value);
    }

    /// <summary>
    /// Gets or sets the text style of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="FontAttributes.None">FontAttributes.None</see>
    /// </default>
    public FontAttributes FontAttributes
    {
        get => (FontAttributes)GetValue(FontAttributesProperty);
        set => SetValue(FontAttributesProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the label reflects the text scaling preferences set in the operating system.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public bool FontAutoScalingEnabled
    {
        get => (bool)GetValue(FontAutoScalingEnabledProperty);
        set => SetValue(FontAutoScalingEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the font size of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="MaterialFontSize.BodyLarge">MaterialFontSize.BodyLarge</see> / Tablet: 19 - Phone: 16
    /// </default>
    public double FontSize
    {
        get => (double)GetValue(FontSizeProperty);
        set => SetValue(FontSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the casing of the label.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TextTransform.Default">TextTransform.Default</see>
    /// </default>
    public TextTransform LabelTransform
    {
        get => (TextTransform)GetValue(LabelTransformProperty);
        set => SetValue(LabelTransformProperty, value);
    }

    /// <summary>
    /// Gets or sets whether the rating control is enabled.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="true">True</see>
    /// </default>
    public new bool IsEnabled
    {
        get => (bool)GetValue(IsEnabledProperty);
        set => SetValue(IsEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets an animation to be executed when a rating item is touched.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see cref="TouchAnimationTypes.Fade">TouchAnimationTypes.Fade</see>
    /// </default>
    public TouchAnimationTypes TouchAnimationType
    {
        get => (TouchAnimationTypes)GetValue(TouchAnimationTypeProperty);
        set => SetValue(TouchAnimationTypeProperty, value);
    }

    /// <summary>
    /// Gets or sets a custom animation to be executed when a rating item is touched.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public ITouchAnimation TouchAnimation
    {
        get => (ITouchAnimation)GetValue(TouchAnimationProperty);
        set => SetValue(TouchAnimationProperty, value);
    }

    /// <summary>
    /// Gets or sets the stroke <see cref="Color">color</see> of the default star icons.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// Theme: Light: <see cref="MaterialLightTheme.Primary">MaterialLightTheme.Primary</see> - Dark: <see cref="MaterialDarkTheme.Primary">MaterialDarkTheme.Primary</see>
    /// </default>
    /// <remarks>It is also used to fill the selected stars. It has no effect when custom icons are set.</remarks>
    public Color StrokeColor
    {
        get => (Color)GetValue(StrokeColorProperty);
        set => SetValue(StrokeColorProperty, value);
    }

    /// <summary>
    /// Gets or sets the stroke thickness of the default star icons.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 2
    /// </default>
    /// <remarks>It has no effect when custom icons are set.</remarks>
    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }

    /// <summary>
    /// Gets or sets the image displayed on every rating item when it is selected.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>
    /// When no icon is set, the rating draws star icons.
    /// </remarks>
    public ImageSource SelectedIconSource
    {
        get => (ImageSource)GetValue(SelectedIconSourceProperty);
        set => SetValue(SelectedIconSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the image displayed on every rating item when it is not selected.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>
    /// When no icon is set, the rating draws star icons.
    /// </remarks>
    public ImageSource UnselectedIconSource
    {
        get => (ImageSource)GetValue(UnselectedIconSourceProperty);
        set => SetValue(UnselectedIconSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets a different image for each rating item when it is selected.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>
    /// It is used only when <see cref="SelectedIconSource">SelectedIconSource</see> is not set.
    /// When both <see cref="SelectedIconsSource">SelectedIconsSource</see> and <see cref="UnselectedIconsSource">UnselectedIconsSource</see> are set,
    /// the number of items is the smaller of their counts and <see cref="ItemsSize">ItemsSize</see> is ignored.
    /// </remarks>
    public IEnumerable<ImageSource> SelectedIconsSource
    {
        get => (IEnumerable<ImageSource>)GetValue(SelectedIconsSourceProperty);
        set => SetValue(SelectedIconsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets a different image for each rating item when it is not selected.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>
    /// It is used only when <see cref="UnselectedIconSource">UnselectedIconSource</see> is not set.
    /// When both <see cref="SelectedIconsSource">SelectedIconsSource</see> and <see cref="UnselectedIconsSource">UnselectedIconsSource</see> are set,
    /// the number of items is the smaller of their counts and <see cref="ItemsSize">ItemsSize</see> is ignored.
    /// </remarks>
    public IEnumerable<ImageSource> UnselectedIconsSource
    {
        get => (IEnumerable<ImageSource>)GetValue(UnselectedIconsSourceProperty);
        set => SetValue(UnselectedIconsSourceProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of items in the rating.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 5
    /// </default>
    /// <remarks>It is ignored when both <see cref="SelectedIconsSource">SelectedIconsSource</see> and <see cref="UnselectedIconsSource">UnselectedIconsSource</see> are set.</remarks>
    public int ItemsSize
    {
        get => (int)GetValue(ItemsSizeProperty);
        set => SetValue(ItemsSizeProperty, value);
    }

    /// <summary>
    /// Gets or sets the number of items per row in the rating.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 5
    /// </default>
    public int ItemsPerRow
    {
        get => (int)GetValue(ItemsPerRowProperty);
        set => SetValue(ItemsPerRowProperty, value);
    }

    /// <summary>
    /// Gets or sets the value of the rating: the number of selected items.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// 0
    /// </default>
    /// <remarks>Tapping an item sets the value to its position (starting at 1). Tapping the first item when the value is 1 resets it to 0.</remarks>
    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>
    /// Gets or sets the command to invoke when the value changes.
    /// This is a bindable property.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    /// <remarks>The command runs whenever <see cref="Value">Value</see> changes, including when it is set in code, and only when <see cref="ICommand.CanExecute(object)">ICommand.CanExecute</see> returns <see langword="true"/>. The command parameter is the new value.</remarks>
    public ICommand ValueChangedCommand
    {
        get => (ICommand)GetValue(ValueChangedCommandProperty);
        set => SetValue(ValueChangedCommandProperty, value);
    }
    
    /// <summary>
    /// Gets or sets a value that allows the automation framework to find and interact with this element.
    /// This is a bindable property.
    /// </summary>
    /// <remarks>
    /// This value may only be set once on an element.
    /// 
    /// When set on this control, the <see cref="AutomationId">AutomationId</see> is also used as a base identifier for its internal elements:
    /// - The label uses the identifier "{AutomationId}_Label".
    /// - Item buttons use the identifier "{AutomationId}_Item_{index}".
    /// 
    /// This convention allows automated tests and accessibility tools to consistently locate all subelements of the control.
    /// </remarks>
    public new string AutomationId
    {
        get => (string)GetValue(AutomationIdProperty);
        set => SetValue(AutomationIdProperty, value);
    }

    #endregion Properties

    #region Events

    /// <summary>
    /// Occurs when the value changes, including when it is set in code.
    /// </summary>
    public event EventHandler<MaterialRatingSelectedEventArgs>? ValueChanged;

    #endregion

    #region Constructors

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialRating">MaterialRating</see> class.
    /// </summary>
    public MaterialRating()
    {
        this.SetAppTheme(LabelColorProperty, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Dark);
        this.SetAppTheme(StrokeColorProperty, ((AppThemeBindingExtension)DefaultStrokeColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultStrokeColor.Invoke(this)).Dark);

        Grid mainLayout = new()
        {
            Margin = new Thickness(0),
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Fill,
            RowSpacing = 0,
            RowDefinitions = new()
            {
                new()
                {
                    Height =  GridLength.Auto
                },
                new()
                {
                    Height = GridLength.Auto
                }
            },
            ColumnDefinitions = new()
            {
                new()
                {
                    Width = GridLength.Star
                }
            }
        };

        MaterialLabel label = new()
        {
            TextColor = LabelColor,
            Text = Label,
            HorizontalOptions = LayoutOptions.Start,
            VerticalOptions = LayoutOptions.Center,
        };
        label.SetValue(Grid.RowProperty, 0);

        label.SetBinding(MaterialLabel.TextProperty, new Binding(nameof(Label), source: this));
        label.SetBinding(MaterialLabel.TextColorProperty, new Binding(nameof(LabelColor), source: this));
        label.SetBinding(MaterialLabel.FontFamilyProperty, new Binding(nameof(FontFamily), source: this));
        label.SetBinding(MaterialLabel.CharacterSpacingProperty, new Binding(nameof(CharacterSpacing), source: this));
        label.SetBinding(MaterialLabel.FontAttributesProperty, new Binding(nameof(FontAttributes), source: this));
        label.SetBinding(MaterialLabel.FontAutoScalingEnabledProperty, new Binding(nameof(FontAutoScalingEnabled), source: this));
        label.SetBinding(MaterialLabel.FontSizeProperty, new Binding(nameof(FontSize), source: this));
        label.SetBinding(MaterialLabel.TextTransformProperty, new Binding(nameof(LabelTransform), source: this));
        label.SetBinding(MaterialLabel.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        label.SetBinding(MaterialLabel.IsVisibleProperty, new Binding(nameof(Label), source: this, converter: new IsNotNullOrEmptyConverter()));
        label.SetBinding(MaterialLabel.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: $"Label"));

        mainLayout.Children.Add(label);

        _containerLayout = new()
        {
            Margin = new Thickness(0),
            Padding = new Thickness(0),
            ColumnSpacing = 0,
            RowSpacing = 0,
            HorizontalOptions = LayoutOptions.Fill
        };

        _containerLayout.SetBinding(Grid.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        _containerLayout.SetValue(Grid.RowProperty, 1);

        mainLayout.Children.Add(_containerLayout);

        SetGridContent();

        Content = mainLayout;
    }

    #endregion Constructors

    #region Methods

    /// <summary>
    /// Updates the item icons for the new value, runs <see cref="ValueChangedCommand">ValueChangedCommand</see> and raises <see cref="ValueChanged">ValueChanged</see>.
    /// It is called by the control when <see cref="Value">Value</see> changes; it is not meant to be called directly.
    /// </summary>
    /// <param name="control">The rating whose items are updated.</param>
    /// <param name="newValue">The new value.</param>
    public void OnValuePropertyChanged(MaterialRating control, object newValue)
    {
        if (newValue is not null && int.TryParse(newValue.ToString(), out int value))
        {
            for (int position = 0; position < control._containerLayout.Children.Count; position++)
            {
                var item = control._containerLayout.Children[position];
                SetIconsRatingControl(item, value, position);
            }
        }

        if (ValueChangedCommand != null && ValueChangedCommand.CanExecute(Value))
        {
            ValueChangedCommand.Execute(Value);
        }

        ValueChanged?.Invoke(this, new MaterialRatingSelectedEventArgs(Value));
    }

    // Set the content of the container of the ratings
    private void SetGridContent()
    {
        var useDefaultIcon = GetIfUseDefaultIcon();

        var itemsSize = ItemsSize;
        var useCustomIconsForEachRating = SelectedIconsSource is not null && UnselectedIconsSource is not null;
        if (useCustomIconsForEachRating) 
        {
            itemsSize = Math.Min(SelectedIconsSource!.Count(), UnselectedIconsSource!.Count());
        }

        int rows = (int)Math.Ceiling(itemsSize * 1.0 / ItemsPerRow * 1.0);
        var itemsPerRow = ItemsPerRow;
        if (rows == 1 && useCustomIconsForEachRating)
        {
            itemsPerRow = Math.Min(SelectedIconsSource!.Count(), UnselectedIconsSource!.Count());
        }

        _containerLayout.RowDefinitions = new RowDefinitionCollection();
        _containerLayout.ColumnDefinitions = new ColumnDefinitionCollection();
        _containerLayout.Children.Clear();

        AddRowsDefinitions(rows);
        AddColumnsDefinitions(itemsPerRow);
        PopulateGrid(rows, itemsPerRow, itemsSize, useDefaultIcon);
    }

    // Add all rating icons
    private void PopulateGrid(int rows, int columns, int itemsSize, bool useDefaultIcon)
    {
        int populatedObjects = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < columns; j++)
            {
                if (populatedObjects == itemsSize)
                    return;

                int value = populatedObjects;

                ++populatedObjects;

                if (!useDefaultIcon)
                {
                    AddMaterialIconAsRating(i, j, value, populatedObjects);
                }
                else
                {
                    AddCustomGridAsRating(i, j, value);
                }
            }
        }
    }

    // Add ContentViewButton as rating icon
    private void AddCustomGridAsRating(int row, int column, int value)
    {
        // Add element at row,column position on grid
        var customGrid = new MaterialViewButton()
        {
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Command = new Command((e) => OnTapped((int)(e))),
            CommandParameter = value + 1,
            TouchAnimationType = TouchAnimationType,
            TouchAnimation = TouchAnimation,
            Padding = 4,
            WidthRequest = 50,
            HeightRequest = 50,
            Margin = new Thickness(3),
        };

        customGrid.SetValue(Grid.RowProperty, row);
        customGrid.SetValue(Grid.ColumnProperty, column);

        customGrid.SetBinding(Grid.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        customGrid.SetBinding(Grid.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: $"Item_{value}"));

        SetIconsRatingControl(customGrid, this.Value);

        _containerLayout.Children.Add(customGrid);
    }

    // Add MaterialIconButton as rating icon, populatedObjects is used to know the position of the icon.
    private void AddMaterialIconAsRating(int row, int column, int value, int populatedObjects)
    {
        // Add element at row,column position on grid
        var customImageButton = new MaterialIconButton()
        {
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center,
            Type = MaterialIconButtonType.Standard,
            Command = new Command((e) => OnTapped((int)(e))),
            CommandParameter = value + 1,
            TouchAnimationType = TouchAnimationType,
            TouchAnimation = TouchAnimation,
            Padding = 4,
            Margin = new Thickness(3),
            Style = GetStyleForMaterialRating(),
            ApplyIconTintColor = false
        };

        customImageButton.SetValue(Grid.RowProperty, row);
        customImageButton.SetValue(Grid.ColumnProperty, column);

        customImageButton.SetBinding(MaterialIconButton.IsEnabledProperty, new Binding(nameof(IsEnabled), source: this));
        customImageButton.SetBinding(MaterialIconButton.AutomationIdProperty, new Binding(nameof(AutomationId), source: this, converter: new AutomationIdConverter(), converterParameter: $"Item_{value}"));

        SetIconsRatingControl(customImageButton, this.Value, populatedObjects - 1);

        _containerLayout.Children.Add(customImageButton);
    }

    // Create a style for MaterialIconButton used in MaterialRating
    private Style GetStyleForMaterialRating()
    {
        var commonStatesGroup = new VisualStateGroup { Name = nameof(VisualStateManager.CommonStates) };

        var pressedState = new VisualState { Name = ButtonCommonStates.Pressed };

        commonStatesGroup.States.Add(new VisualState { Name = ButtonCommonStates.Normal });
        commonStatesGroup.States.Add(pressedState);

        var style = new Style(typeof(MaterialIconButton));
        style.Setters.Add(VisualStateManager.VisualStateGroupsProperty, new VisualStateGroupList() { commonStatesGroup });

        return style;
    }

    // Add row definitions for rating container
    private void AddRowsDefinitions(int rows)
    {
        // Set row definitions of grid
        for (int i = 0; i < rows; i++)
            _containerLayout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
    }

    // Add columns definitions for rating container
    private void AddColumnsDefinitions(int columns)
    {
        // Set columns definitions of grid
        for (int i = 0; i < columns; i++)
            _containerLayout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(ItemsPerRow / 100.0, GridUnitType.Star) });
    }

    // Get if use the default icon, a star. Returns true if it should draw star; otherwise, false.
    private bool GetIfUseDefaultIcon()
    {
        return SelectedIconSource is null &&
               UnselectedIconSource is null &&
               SelectedIconsSource is null &&
               UnselectedIconsSource is null;
    }

    // Event to set the Value
    private void OnTapped(int value)
    {
        if (IsEnabled)
        {
            if (Value == 1 && value == 1)
            {
                Value = 0;
            }
            else
            {
                Value = value;
            }
        }
    }

    /// <summary>
    /// Updates the icon of a rating item according to the given value.
    /// It is used internally by the control; it is not meant to be called directly.
    /// </summary>
    /// <param name="item">The rating item to update.</param>
    /// <param name="value">The rating value used to decide whether the item is selected.</param>
    /// <param name="position">The zero-based position of the item; required when custom icons are used.</param>
    public void SetIconsRatingControl(object item, int value, int? position = null)
    {
        if (item is MaterialIconButton iconButton)
        {
            UpdateIconButtonAppearance(iconButton, value, position!.Value);
        }
        else if (item is MaterialViewButton gridContainer)
        {
            UpdateGridContainerAppearance(gridContainer, value);
        }
    }

    // Set image of the icon container
    private void UpdateIconButtonAppearance(MaterialIconButton iconButton, int value, int position)
    {
        bool isSelected = iconButton.CommandParameter != null && (int)iconButton.CommandParameter <= value;

        if (isSelected)
        {
            if (SelectedIconSource != null)
            {
                iconButton.ImageSource = SelectedIconSource;
            }
            else
            {
                var selectedIcon = SelectedIconsSource?.ElementAtOrDefault(position);
                if (selectedIcon != null)
                {
                    iconButton.ImageSource = selectedIcon;
                }
            }
        }
        else
        {
            if (UnselectedIconSource != null)
            {
                iconButton.ImageSource = UnselectedIconSource;
            }
            else
            {
                var unselectedIcon = UnselectedIconsSource?.ElementAtOrDefault(position);
                if (unselectedIcon != null)
                {
                    iconButton.ImageSource = unselectedIcon;
                }
            }
        }
    }

    // Add a star to container with a value. If is selected, draws a filled start; otherwise, outline star
    private void UpdateGridContainerAppearance(MaterialViewButton gridContainer, int value)
    {
        double size = Math.Min(gridContainer.Width, gridContainer.Height) - 10;
        if (size < 1)
            size = 40;

        bool isSelected = gridContainer.CommandParameter != null && (int)gridContainer.CommandParameter <= value;

        var filledBrush = new SolidColorBrush(StrokeColor);
        
        var starPath = new Path
        {
            Data = CreateStarPathGeometry(size, size),
            Fill = isSelected ? filledBrush : null!, // Shape.Fill is annotated non-nullable but null (its default) means no fill
            Stroke = new SolidColorBrush(StrokeColor),
            StrokeThickness = StrokeThickness,
            VerticalOptions = LayoutOptions.Center,
            HorizontalOptions = LayoutOptions.Center
        };
        
        filledBrush.SetBinding(SolidColorBrush.ColorProperty, new Binding(nameof(StrokeColor), source: this));
        starPath.SetBinding(Path.StrokeProperty, new Binding(nameof(StrokeColor), source: this));
        
        gridContainer.Content = starPath;
    }

    // Used to draw a star, returns the path geometry of the star
    private PathGeometry CreateStarPathGeometry(double width, double height)
    {
        // Define the points of the star based on the width and height
        double centerX = width / 2;
        double centerY = height / 2;
        double radius = Math.Min(centerX, centerY);

        var pathFigure = new PathFigure { StartPoint = new Point(centerX, centerY - radius) };

        for (int i = 1; i < 10; i++)
        {
            double angle = Math.PI / 5 * i;
            double x = centerX + radius * Math.Sin(angle) * (i % 2 == 0 ? 1 : 0.5);
            double y = centerY - radius * Math.Cos(angle) * (i % 2 == 0 ? 1 : 0.5);
            pathFigure.Segments.Add(new LineSegment { Point = new Point(x, y) });
        }

        // Close the figure
        pathFigure.IsClosed = true;

        var pathGeometry = new PathGeometry();
        pathGeometry.Figures.Add(pathFigure);
        return pathGeometry;
    }

    // We override this method to execute SetGridContent when some property of rating changed that is used to populate the rating icons
    /// <inheritdoc />
    protected override void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        // Always notify first: bindings, triggers and the handler rely on PropertyChanged.
        base.OnPropertyChanged(propertyName);

        switch (propertyName)
        {
            case nameof(ItemsSize):
            case nameof(ItemsPerRow):
            case nameof(UnselectedIconSource):
            case nameof(SelectedIconSource):
            case nameof(TouchAnimationType):
            case nameof(TouchAnimation):
            case nameof(SelectedIconsSource):
            case nameof(UnselectedIconsSource):
                SetGridContent();
                break;
        }
    }

    /// <inheritdoc />
    protected override void ChangeVisualState()
    {
        if (!IsEnabled)
        {
            VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Disabled);
        }
        else
        {
            VisualStateManager.GoToState(this, VisualStateManager.CommonStates.Normal);
        }
    }

    #endregion Methods

    #region Styles

    internal static IEnumerable<Style> GetStyles()
    {
        var resourceDictionary = new MaterialRatingStyles();
        return resourceDictionary.Values.OfType<Style>();
    }

    #endregion Styles
}