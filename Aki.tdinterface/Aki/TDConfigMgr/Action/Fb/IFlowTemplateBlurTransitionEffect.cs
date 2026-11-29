using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTemplateBlurTransitionEffect : IFlowTemplateTransitionEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateBlurTransitionEffect Instance;

	public override EFlowTemplateTransitionEffectType Type => (EFlowTemplateTransitionEffectType)Instance.Type;

	public virtual float Aperture => Instance.Aperture;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float FadeOutTime => Instance.FadeOutTime;

	public static IFlowTemplateBlurTransitionEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateBlurTransitionEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTemplateBlurTransitionEffect
		{
			Instance = instance.Value
		};
	}
}
