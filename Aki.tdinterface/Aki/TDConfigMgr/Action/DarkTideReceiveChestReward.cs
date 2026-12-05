using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideReceiveChestReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideReceiveChestReward? FbInstance;

	public static DarkTideReceiveChestReward Create(Aki.TDConfigMgr.Action.Fb.DarkTideReceiveChestReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideReceiveChestReward
		{
			FbInstance = instance
		};
	}
}
