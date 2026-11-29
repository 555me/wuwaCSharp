using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SyncVarToActorState : ActionParams
{
	private ISyncVarToActorState Instance;

	public virtual string VarName => Instance.VarName;

	public virtual string StateKey => Instance.StateKey;

	public static SyncVarToActorState Create(ISyncVarToActorState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SyncVarToActorState
		{
			Instance = instance.Value
		};
	}
}
