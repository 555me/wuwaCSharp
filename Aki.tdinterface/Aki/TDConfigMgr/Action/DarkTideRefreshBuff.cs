using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DarkTideRefreshBuff : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DarkTideRefreshBuff? FbInstance;

	public static DarkTideRefreshBuff Create(Aki.TDConfigMgr.Action.Fb.DarkTideRefreshBuff? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DarkTideRefreshBuff
		{
			FbInstance = instance
		};
	}
}
