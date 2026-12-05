using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeActorState : ActionParams
{
	private IChangeActorState Instance;

	public virtual string State => Instance.State;

	public static ChangeActorState Create(IChangeActorState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeActorState
		{
			Instance = instance.Value
		};
	}
}
