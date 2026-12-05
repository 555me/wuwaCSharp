using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeBehaviorState : ActionParams
{
	private IChangeBehaviorState Instance;

	public virtual int StateId => Instance.StateId;

	public virtual bool IsInstant => Instance.IsInstant;

	public static ChangeBehaviorState Create(IChangeBehaviorState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeBehaviorState
		{
			Instance = instance.Value
		};
	}
}
