using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeState : ActionParams
{
	private IChangeState Instance;

	public virtual int StateId => Instance.StateId;

	public static ChangeState Create(IChangeState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeState
		{
			Instance = instance.Value
		};
	}
}
