using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechStuntT
{
	public ELeisureInteract Type { get; set; }

	public TMechStuntConfigUnion StuntConfig { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public bool CanInterrupt { get; set; }

	public byte NullMask { get; set; }

	public IMechStuntT()
	{
		Type = ELeisureInteract.CustomSkill;
		StuntConfig = null;
		TargetPos = null;
		CanInterrupt = false;
		NullMask = 0;
	}
}
