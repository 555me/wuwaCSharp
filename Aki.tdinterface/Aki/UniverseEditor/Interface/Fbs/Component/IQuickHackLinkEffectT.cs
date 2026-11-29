using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IQuickHackLinkEffectT
{
	public string RequiredState { get; set; }

	public string EffectPath { get; set; }

	public IVectorInfoT StartPoint { get; set; }

	public IVectorInfoT EndPoint { get; set; }

	public IQuickHackLinkEffectT()
	{
		RequiredState = null;
		EffectPath = null;
		StartPoint = null;
		EndPoint = null;
	}
}
