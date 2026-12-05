using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetForceLock : ActionParams
{
	private ISetForceLock Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual bool IsLocked => Instance.IsLocked;

	public static SetForceLock Create(ISetForceLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetForceLock
		{
			Instance = instance.Value
		};
	}
}
