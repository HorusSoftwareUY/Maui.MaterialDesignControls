namespace HorusStudio.Maui.MaterialDesignControls
{
    /// <summary>
    /// Defines the Material Design typography styles for <see cref="MaterialLabel">MaterialLabel</see>. Each value lists its default font size.
    /// </summary>
    public enum LabelTypes
    {
        /// <summary>Tablet: 80, Phone: 57</summary>
        DisplayLarge,
        /// <summary>Tablet: 62, Phone: 45</summary>
        DisplayMedium,
        /// <summary>Tablet: 50, Phone: 36</summary>
        DisplaySmall,
        /// <summary>Tablet: 44, Phone: 32</summary>
        HeadlineLarge,
        /// <summary>Tablet: 38, Phone: 28</summary>
        HeadlineMedium,
        /// <summary>Tablet: 32, Phone: 24</summary>
        HeadlineSmall,
        /// <summary>Tablet: 26, Phone: 22</summary>
        TitleLarge,
        /// <summary>Tablet: 19, Phone: 16</summary>
        TitleMedium,
        /// <summary>Tablet: 17, Phone: 14</summary>
        TitleSmall,
        /// <summary>Tablet: 19, Phone: 16</summary>
        BodyLarge,
        /// <summary>Tablet: 17, Phone: 14</summary>
        BodyMedium,
        /// <summary>Tablet: 15, Phone: 12</summary>
        BodySmall,
        /// <summary>Tablet: 17, Phone: 14</summary>
        LabelLarge,
        /// <summary>Tablet: 15, Phone: 12</summary>
        LabelMedium,
        /// <summary>Tablet: 14, Phone: 11</summary>
        LabelSmall
    }

    /// <summary>
    /// Labels help make writing legible and beautiful, and follow Material Design Guidelines. <see href="https://m3.material.io/styles/typography/overview">See more</see>.
    /// </summary>
    /// <example>
    ///
    /// <img>https://raw.githubusercontent.com/HorusSoftwareUY/MaterialDesignControlsPlugin/develop/screenshots/MaterialLabel.jpg</img>
    ///
    /// <h3>XAML sample</h3>
    /// <code>
    /// <xaml>
    /// xmlns:material="clr-namespace:HorusStudio.Maui.MaterialDesignControls;assembly=HorusStudio.Maui.MaterialDesignControls"
    /// 
    /// &lt;material:MaterialLabel 
    ///        Type="HeadlineLarge"
    ///        Text="Headline large"/&gt;
    /// </xaml>
    /// </code>
    /// 
    /// <h3>C# sample</h3>
    /// <code>                
    /// var label = new MaterialLabel()
    /// {
    ///     Type = LabelTypes.HeadlineLarge,
    ///     Text = "Headline large"
    /// };
    ///</code>
    ///
    /// [See more example](../../samples/HorusStudio.Maui.MaterialDesignControls.Sample/Pages/LabelPage.xaml)
    ///
    /// </example>
    /// <todoList>
    /// * [iOS] FontAttributes doesn't work (MAUI issue).
    /// </todoList>
    public class MaterialLabel : Label
    {
        #region Attributes

        private const LabelTypes DefaultType = LabelTypes.BodyMedium;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamily = _ => MaterialFontFamily.Default;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamilyRegular = _ => MaterialFontFamily.Regular;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultFontFamilyMedium = _ => MaterialFontFamily.Medium;
        private static readonly BindableProperty.CreateDefaultValueDelegate DefaultTextColor = _ => new AppThemeBindingExtension { Light = MaterialLightTheme.Text, Dark = MaterialDarkTheme.Text };

        #endregion Attributes

        #region Bindable Properties

        /// <summary>
        /// The backing store for the <see cref="Type">Type</see> bindable property.
        /// </summary>
        public static readonly BindableProperty TypeProperty = BindableProperty.Create(nameof(Type), typeof(LabelTypes), typeof(MaterialLabel), defaultValue: DefaultType, propertyChanged: (bindable, oldValue, newValue) =>
        {
            if (bindable is MaterialLabel self)
            {
                if (Enum.IsDefined(typeof(LabelTypes), oldValue) &&
                    Enum.IsDefined(typeof(LabelTypes), newValue) &&
                    (LabelTypes)oldValue != (LabelTypes)newValue)
                {
                    self.TypeChanged((LabelTypes)newValue);
                }
            }
        });

        /// <summary>
        /// The backing store for the <see cref="FontFamily">FontFamily</see> bindable property.
        /// </summary>
        public new static readonly BindableProperty FontFamilyProperty = BindableProperty.Create(nameof(FontFamily), typeof(string), typeof(MaterialLabel), defaultValueCreator: DefaultFontFamily, propertyChanged: (bindable, _, _) =>
        {
            if (bindable is MaterialLabel self)
            {
                self.SetFontFamily();
            }
        });

        /// <summary>
        /// The backing store for the <see cref="FontFamilyRegular">FontFamilyRegular</see> bindable property.
        /// </summary>
        public static readonly BindableProperty FontFamilyRegularProperty = BindableProperty.Create(nameof(FontFamilyRegular), typeof(string), typeof(MaterialLabel), defaultValueCreator: DefaultFontFamilyRegular);

        /// <summary>
        /// The backing store for the <see cref="FontFamilyMedium">FontFamilyMedium</see> bindable property.
        /// </summary>
        public static readonly BindableProperty FontFamilyMediumProperty = BindableProperty.Create(nameof(FontFamilyMedium), typeof(string), typeof(MaterialLabel), defaultValueCreator: DefaultFontFamilyMedium);

        /// <summary>
        /// The backing store for the <see cref="TextColor">TextColor</see> bindable property.
        /// </summary>
        public new static readonly BindableProperty TextColorProperty = BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(MaterialLabel), defaultValueCreator: DefaultTextColor);

        #endregion Bindable Properties

        #region Properties

        /// <summary>
        /// Gets or sets the label type according to <see cref="LabelTypes">LabelTypes</see>.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="LabelTypes.BodyMedium">LabelTypes.BodyMedium</see>
        /// </default>
        /// <remarks>Setting the type sets the font family (<see cref="FontFamilyRegular">FontFamilyRegular</see> or <see cref="FontFamilyMedium">FontFamilyMedium</see>), the character spacing and the font size of the label.</remarks>
        public LabelTypes Type
        {
            get => (LabelTypes)GetValue(TypeProperty);
            set => SetValue(TypeProperty, value);
        }

        /// <summary>
        /// Gets or sets the font family for the label.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontFamily.Default">MaterialFontFamily.Default</see>
        /// </default>
        /// <remarks>Setting it overrides the font family set by <see cref="Type">Type</see>.</remarks>
        public new string FontFamily
        {
            get => (string)GetValue(FontFamilyProperty);
            set => SetValue(FontFamilyProperty, value);
        }

        /// <summary>
        /// Gets or sets the regular font family for the label, used by the Display, Headline, Title large and Body types.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontFamily.Regular">MaterialFontFamily.Regular</see>
        /// </default>
        public string FontFamilyRegular
        {
            get => (string)GetValue(FontFamilyRegularProperty);
            set => SetValue(FontFamilyRegularProperty, value);
        }

        /// <summary>
        /// Gets or sets the medium font family for the label, used by the Title medium, Title small and Label types.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// <see cref="MaterialFontFamily.Medium">MaterialFontFamily.Medium</see>
        /// </default>
        public string FontFamilyMedium
        {
            get => (string)GetValue(FontFamilyMediumProperty);
            set => SetValue(FontFamilyMediumProperty, value);
        }

        /// <summary>
        /// Gets or sets the <see cref="Color">color</see> for the text of the label.
        /// This is a bindable property.
        /// </summary>
        /// <default>
        /// Theme: Light: <see cref="MaterialLightTheme.Text">MaterialLightTheme.Text</see> - Dark: <see cref="MaterialDarkTheme.Text">MaterialDarkTheme.Text</see>
        /// </default>
        public new Color TextColor
        {
            get => (Color)GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        #endregion Properties

        #region Constructors

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialLabel">MaterialLabel</see> class.
        /// </summary>
        public MaterialLabel()
        {
            this.SetAppTheme(TextColorProperty, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Light, ((AppThemeBindingExtension)DefaultTextColor.Invoke(this)).Dark);

            base.TextColor = this.TextColor;
            base.FontFamily = this.FontFamily;

            SetBinding(Label.TextColorProperty, new Binding(nameof(TextColor), source: this));

            if (Type == DefaultType)
            {
                TypeChanged(Type);
            }
        }

        #endregion Constructors

        #region Methods

        private void SetFontFamily()
        {
            base.FontFamily = this.FontFamily;
        }

        private void TypeChanged(LabelTypes type)
        {
            switch (type)
            {
                case LabelTypes.DisplayLarge:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.DisplayLarge;
                    FontSize = MaterialFontSize.DisplayLarge;
                    break;
                case LabelTypes.DisplayMedium:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.DisplayMedium;
                    FontSize = MaterialFontSize.DisplayMedium;
                    break;
                case LabelTypes.DisplaySmall:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.DisplaySmall;
                    FontSize = MaterialFontSize.DisplaySmall;
                    break;
                case LabelTypes.HeadlineLarge:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.HeadlineLarge;
                    FontSize = MaterialFontSize.HeadlineLarge;
                    break;
                case LabelTypes.HeadlineMedium:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.HeadlineMedium;
                    FontSize = MaterialFontSize.HeadlineMedium;
                    break;
                case LabelTypes.HeadlineSmall:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.HeadlineSmall;
                    FontSize = MaterialFontSize.HeadlineSmall;
                    break;
                case LabelTypes.TitleLarge:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.TitleLarge;
                    FontSize = MaterialFontSize.TitleLarge;
                    break;
                case LabelTypes.TitleMedium:
                    base.FontFamily = FontFamilyMedium;
                    CharacterSpacing = MaterialFontTracking.TitleMedium;
                    FontSize = MaterialFontSize.TitleMedium;
                    break;
                case LabelTypes.TitleSmall:
                    base.FontFamily = FontFamilyMedium;
                    CharacterSpacing = MaterialFontTracking.TitleSmall;
                    FontSize = MaterialFontSize.TitleSmall;
                    break;
                case LabelTypes.BodyLarge:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.BodyLarge;
                    FontSize = MaterialFontSize.BodyLarge;
                    break;
                case LabelTypes.BodyMedium:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.BodyMedium;
                    FontSize = MaterialFontSize.BodyMedium;
                    break;
                case LabelTypes.BodySmall:
                    base.FontFamily = FontFamilyRegular;
                    CharacterSpacing = MaterialFontTracking.BodySmall;
                    FontSize = MaterialFontSize.BodySmall;
                    break;
                case LabelTypes.LabelLarge:
                    base.FontFamily = FontFamilyMedium;
                    CharacterSpacing = MaterialFontTracking.LabelLarge;
                    FontSize = MaterialFontSize.LabelLarge;
                    break;
                case LabelTypes.LabelMedium:
                    base.FontFamily = FontFamilyMedium;
                    CharacterSpacing = MaterialFontTracking.LabelMedium;
                    FontSize = MaterialFontSize.LabelMedium;
                    break;
                case LabelTypes.LabelSmall:
                    base.FontFamily = FontFamilyMedium;
                    CharacterSpacing = MaterialFontTracking.LabelSmall;
                    FontSize = MaterialFontSize.LabelSmall;
                    break;
            }
        }

        #endregion Methods
    }
}