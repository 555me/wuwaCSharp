using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowTemplateTransitionEffect
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateTransitionEffect Instance;

	public virtual EFlowTemplateTransitionEffectType Type => (EFlowTemplateTransitionEffectType)Instance.Type;

	public static IFlowTemplateTransitionEffect Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowTemplateTransitionEffect? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowTemplateTransitionEffect
		{
			Instance = instance.Value
		};
	}
}
