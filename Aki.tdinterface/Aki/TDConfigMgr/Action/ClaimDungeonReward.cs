using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClaimDungeonReward : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClaimDungeonReward? FbInstance;

	public static ClaimDungeonReward Create(Aki.TDConfigMgr.Action.Fb.ClaimDungeonReward? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClaimDungeonReward
		{
			FbInstance = instance
		};
	}
}
