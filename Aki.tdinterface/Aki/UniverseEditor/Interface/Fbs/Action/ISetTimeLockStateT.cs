namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetTimeLockStateT
{
	public ELockState LockState { get; set; }

	public ISetTimeLockStateT()
	{
		LockState = ELockState.Lock;
	}
}
