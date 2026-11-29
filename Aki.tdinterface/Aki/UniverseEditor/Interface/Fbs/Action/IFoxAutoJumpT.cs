using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFoxAutoJumpT
{
	public ELeisureInteract Type { get; set; }

	public IVectorInfoT LandPosition { get; set; }

	public IFoxAutoJumpT()
	{
		Type = ELeisureInteract.CustomSkill;
		LandPosition = null;
	}
}
