using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClaimLevelPlayReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClaimLevelPlayReward? FbInstance;

	public static ClaimLevelPlayReward Create(Aki.TDConfigMgr.Action.Fb.ClaimLevelPlayReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClaimLevelPlayReward
		{
			FbInstance = instance
		};
	}
}
