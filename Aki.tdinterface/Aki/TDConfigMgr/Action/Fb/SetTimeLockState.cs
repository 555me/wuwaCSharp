using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetTimeLockState : ActionParams
{
	private ISetTimeLockState Instance;

	public virtual ELockState LockState => (ELockState)Instance.LockState;

	public static SetTimeLockState Create(ISetTimeLockState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetTimeLockState
		{
			Instance = instance.Value
		};
	}
}
