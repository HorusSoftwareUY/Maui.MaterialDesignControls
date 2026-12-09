namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Custom handlers to register for customizable Material controls, keyed by control type.
/// </summary>
[System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
public sealed class MaterialHandlerOptions : Dictionary<Type, Type>
{
	/// <summary>
	/// Registers a custom handler for a Material control.
	/// </summary>
	/// <param name="viewType">Type of the Material control, e.g. <c>typeof(MaterialButton)</c>.</param>
	/// <param name="handlerType">Type of the handler. It must inherit from the control's Material*Handler, e.g. <see cref="MaterialButtonHandler">MaterialButtonHandler</see>.</param>
	/// <exception cref="ArgumentException">Thrown when <paramref name="viewType"/> or <paramref name="handlerType"/> is null, or when a handler was already added for <paramref name="viewType"/>.</exception>
	public void AddHandler(Type viewType, Type handlerType)
	{
        if (viewType is null || handlerType is null)
        {
            throw new ArgumentException("One of the configured handlers has a null ViewType or HandlerType");
        }

        Add(viewType, handlerType);
	}
}