namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Font aliases that <see cref="MaterialFontFamily">MaterialFontFamily</see> uses as Regular, Medium and Default.
/// </summary>
/// <param name="Regular">Alias of the font for regular weight texts.</param>
/// <param name="Medium">Alias of the font for medium weight texts.</param>
/// <param name="Default">Alias of the font used by default by most controls.</param>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed record MaterialFontOptions(string Regular, string Medium, string Default);