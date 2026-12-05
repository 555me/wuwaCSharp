using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class EnterPatrolState : ActionParams
{
	private IEnterPatrolState Instance;

	public static EnterPatrolState Create(IEnterPatrolState? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new EnterPatrolState
		{
			Instance = instance.Value
		};
	}
}
