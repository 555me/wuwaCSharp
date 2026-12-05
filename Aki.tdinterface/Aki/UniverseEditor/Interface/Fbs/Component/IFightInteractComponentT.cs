using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFightInteractComponentT
{
	public bool Disabled { get; set; }

	public int LockRange { get; set; }

	public IVectorInfoT LockOffset { get; set; }

	public bool DisableLock { get; set; }

	public IAutoLockControlT LockControl { get; set; }

	public byte NullMask { get; set; }

	public IFightInteractComponentT()
	{
		Disabled = false;
		LockRange = 0;
		LockOffset = null;
		DisableLock = false;
		LockControl = null;
		NullMask = 0;
	}
}
