using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class EnterPatrolState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.EnterPatrolState? FbInstance;

	public static EnterPatrolState Create(Aki.TDConfigMgr.Action.Fb.EnterPatrolState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EnterPatrolState
		{
			FbInstance = instance
		};
	}
}
