using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DangoAbyssCreateRewardTreasureBox : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DangoAbyssCreateRewardTreasureBox? FbInstance;

	public static DangoAbyssCreateRewardTreasureBox Create(Aki.TDConfigMgr.Action.Fb.DangoAbyssCreateRewardTreasureBox? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DangoAbyssCreateRewardTreasureBox
		{
			FbInstance = instance
		};
	}
}
