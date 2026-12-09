using Microsoft.Maui.Handlers;

namespace HorusStudio.Maui.MaterialDesignControls;

/// <summary>
/// Handler for the native slider used inside <see cref="MaterialSlider">MaterialSlider</see>. It extends <see cref="SliderHandler">SliderHandler</see> with Material-specific properties.
/// </summary>
public partial class MaterialSliderHandler : SliderHandler
{
    /// <summary>
    /// Property mapper for <see cref="MaterialSliderHandler">MaterialSliderHandler</see>. It chains <see cref="SliderHandler.Mapper">SliderHandler.Mapper</see>,
    /// so customizations added here only apply to Material controls, never to standard MAUI sliders.
    /// </summary>
    public static new readonly PropertyMapper<ISlider, ISliderHandler> Mapper = new(SliderHandler.Mapper)
    {
        [nameof(CustomSlider.MinimumTrackColor)] = MapDesignProperties,
        [nameof(CustomSlider.MaximumTrackColor)] = MapDesignProperties,
        [nameof(CustomSlider.TrackHeight)] = MapDesignProperties,
        [nameof(CustomSlider.TrackCornerRadius)] = MapDesignProperties,
        [nameof(CustomSlider.ThumbImageSource)] = MapDesignProperties,
        [nameof(CustomSlider.ThumbColor)] = MapDesignProperties,
        [nameof(CustomSlider.ThumbBackgroundColor)] = MapDesignProperties,
        [nameof(CustomSlider.ThumbHeight)] = MapDesignProperties,
        [nameof(CustomSlider.ThumbWidth)] = MapDesignProperties,
        [nameof(CustomSlider.UserInteractionEnabled)] = MapDesignProperties
    };

    /// <summary>
    /// Initializes a new instance of the <see cref="MaterialSliderHandler">MaterialSliderHandler</see> class.
    /// </summary>
    public MaterialSliderHandler() : base(Mapper, CommandMapper)
    {
    }
}
