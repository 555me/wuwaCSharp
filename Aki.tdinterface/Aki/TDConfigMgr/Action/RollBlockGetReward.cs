using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class RollBlockGetReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.RollBlockGetReward? FbInstance;

	public static RollBlockGetReward Create(Aki.TDConfigMgr.Action.Fb.RollBlockGetReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new RollBlockGetReward
		{
			FbInstance = instance
		};
	}
}
