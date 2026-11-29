using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class GetRewardByInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.GetRewardByInteract? FbInstance;

	public static GetRewardByInteract Create(Aki.TDConfigMgr.Action.Fb.GetRewardByInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new GetRewardByInteract
		{
			FbInstance = instance
		};
	}
}
