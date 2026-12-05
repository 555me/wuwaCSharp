using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeNpcPerformState : ActionParams
{
	private IChangeNpcPerformState Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string State => Instance.State;

	public static ChangeNpcPerformState Create(IChangeNpcPerformState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeNpcPerformState
		{
			Instance = instance.Value
		};
	}
}
