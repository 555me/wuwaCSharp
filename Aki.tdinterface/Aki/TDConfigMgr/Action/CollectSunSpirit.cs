using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class CollectSunSpirit : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.CollectSunSpirit? FbInstance;

	public static CollectSunSpirit Create(Aki.TDConfigMgr.Action.Fb.CollectSunSpirit? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CollectSunSpirit
		{
			FbInstance = instance
		};
	}
}
