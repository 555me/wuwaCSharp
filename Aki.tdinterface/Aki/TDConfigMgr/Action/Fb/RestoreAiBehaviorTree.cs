using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RestoreAiBehaviorTree : ActionParams
{
	private IRestoreAiBehaviorTree Instance;

	public virtual string Key => Instance.Key;

	public static RestoreAiBehaviorTree Create(IRestoreAiBehaviorTree? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RestoreAiBehaviorTree
		{
			Instance = instance.Value
		};
	}
}
