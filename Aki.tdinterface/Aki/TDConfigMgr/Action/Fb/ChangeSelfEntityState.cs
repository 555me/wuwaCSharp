using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ChangeSelfEntityState : ActionParams
{
	private IChangeSelfEntityState Instance;

	public virtual string EntityState => Instance.EntityState;

	public static ChangeSelfEntityState Create(IChangeSelfEntityState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ChangeSelfEntityState
		{
			Instance = instance.Value
		};
	}
}
