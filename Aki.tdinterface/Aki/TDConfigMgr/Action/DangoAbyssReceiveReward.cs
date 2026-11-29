using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DangoAbyssReceiveReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DangoAbyssReceiveReward? FbInstance;

	public static DangoAbyssReceiveReward Create(Aki.TDConfigMgr.Action.Fb.DangoAbyssReceiveReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DangoAbyssReceiveReward
		{
			FbInstance = instance
		};
	}
}
