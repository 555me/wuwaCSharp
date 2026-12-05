using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideInteractPickUp : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideInteractPickUp? FbInstance;

	public static DarkTideInteractPickUp Create(Aki.TDConfigMgr.Action.Fb.DarkTideInteractPickUp? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideInteractPickUp
		{
			FbInstance = instance
		};
	}
}
