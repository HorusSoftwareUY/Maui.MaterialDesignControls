using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler for the native button used inside <see cref="MaterialButton">MaterialButton</see>. It extends <see cref="ButtonHandler">ButtonHandler</see> with Material-specific properties.
/// </summary>
public partial class MaterialButtonHandler : ButtonHandler
{
	/// <summary>
	/// Property mapper for <see cref="MaterialButtonHandler"/>. It chains <see cref="ButtonHandler.Mapper"/>,
	/// so customizations added here only apply to Material controls, never to standard MAUI buttons.
	/// </summary>
	public static new readonly PropertyMapper<IButton, IButtonHandler> Mapper = new(ButtonHandler.Mapper)
	{
		[nameof(CustomButton.TextDecorations)] = MapTextDecorations
	};

	/// <summary>
	/// Initializes a new instance of the <see cref="MaterialButtonHandler"/> class.
	/// </summary>
	public MaterialButtonHandler() : base(Mapper, CommandMapper)
	{
	}
}