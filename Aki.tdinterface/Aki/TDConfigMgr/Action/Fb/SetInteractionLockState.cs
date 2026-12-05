using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetInteractionLockState : ActionParams
{
	private ISetInteractionLockState Instance;

	public virtual bool IsLock => Instance.IsLock;

	public static SetInteractionLockState Create(ISetInteractionLockState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetInteractionLockState
		{
			Instance = instance.Value
		};
	}
}
