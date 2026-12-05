using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechBehaviorConfigT
{
	public TMechStuntConfigUnion StuntConfig { get; set; }

	public IVectorInfoT TargetPos { get; set; }

	public bool CanInterrupt { get; set; }

	public byte NullMask { get; set; }

	public IMechBehaviorConfigT()
	{
		StuntConfig = null;
		TargetPos = null;
		CanInterrupt = false;
		NullMask = 0;
	}
}
