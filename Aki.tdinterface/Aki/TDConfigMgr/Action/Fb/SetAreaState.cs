using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetAreaState : ActionParams
{
	private ISetAreaState Instance;

	public virtual int AreaId => Instance.AreaId;

	public virtual int State => Instance.State;

	public static SetAreaState Create(ISetAreaState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetAreaState
		{
			Instance = instance.Value
		};
	}
}
