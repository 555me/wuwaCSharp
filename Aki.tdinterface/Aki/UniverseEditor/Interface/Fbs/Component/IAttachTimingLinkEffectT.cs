using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAttachTimingLinkEffectT
{
	public string EffectPath { get; set; }

	public IVectorInfoT StartPoint { get; set; }

	public IVectorInfoT EndPoint { get; set; }

	public IAttachTimingLinkEffectT()
	{
		EffectPath = null;
		StartPoint = null;
		EndPoint = null;
	}
}
