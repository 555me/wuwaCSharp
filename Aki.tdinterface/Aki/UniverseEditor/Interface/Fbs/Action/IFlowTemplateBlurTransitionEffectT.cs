namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTemplateBlurTransitionEffectT
{
	public EFlowTemplateTransitionEffectType Type { get; set; }

	public float Aperture { get; set; }

	public float FadeInTime { get; set; }

	public float FadeOutTime { get; set; }

	public IFlowTemplateBlurTransitionEffectT()
	{
		Type = EFlowTemplateTransitionEffectType.Blur;
		Aperture = 0f;
		FadeInTime = 0f;
		FadeOutTime = 0f;
	}
}
