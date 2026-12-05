namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowTemplateTransitionEffectT
{
	public EFlowTemplateTransitionEffectType Type { get; set; }

	public IFlowTemplateTransitionEffectT()
	{
		Type = EFlowTemplateTransitionEffectType.Blur;
	}
}
