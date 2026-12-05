using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFailurePoseInteractT
{
	public ELeisureInteract Type { get; set; }

	public IVectorInfoT Rot { get; set; }

	public IFailurePoseInteractT()
	{
		Type = ELeisureInteract.CustomSkill;
		Rot = null;
	}
}
