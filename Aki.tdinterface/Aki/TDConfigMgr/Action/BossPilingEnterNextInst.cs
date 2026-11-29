using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class BossPilingEnterNextInst : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.BossPilingEnterNextInst? FbInstance;

	public static BossPilingEnterNextInst Create(Aki.TDConfigMgr.Action.Fb.BossPilingEnterNextInst? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new BossPilingEnterNextInst
		{
			FbInstance = instance
		};
	}
}
