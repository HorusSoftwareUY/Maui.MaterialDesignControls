using System.Collections.Frozen;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Font families (registered font aliases) used by the library: Default, Regular and Medium. When they are <see langword="null"/>, controls use the platform font. See the <see href="https://m3.material.io/styles/typography/type-scale-tokens">Material Design type scale</see>.
/// </summary>
public static class MaterialFontFamily
{
    internal static FrozenSet<MaterialFont>? Fonts { get; private set; }
    
    /// <summary>
    /// Gets or sets the font family used by default by most controls.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public static string? Default { get; set; } = null;

    /// <summary>
    /// Gets or sets the font family for regular weight texts.
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public static string? Regular { get; set; } = null;

    /// <summary>
    /// Gets or sets the font family for medium weight texts (e.g. button labels).
    /// </summary>
    /// <default>
    /// <see langword="null">Null</see>
    /// </default>
    public static string? Medium { get; set; } = null;

    internal static void Configure(IFontCollection fonts, MaterialFontOptions options)
    {
        Fonts = fonts.Select(f => new MaterialFont(f.Filename, f.Alias)).ToFrozenSet();
        Default = options.Default;
        Regular = options.Regular;
        Medium = options.Medium;
    }
}