using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class UnLimitPlayerOperation : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.UnLimitPlayerOperation? FbInstance;

	public static UnLimitPlayerOperation Create(Aki.TDConfigMgr.Action.Fb.UnLimitPlayerOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new UnLimitPlayerOperation
		{
			FbInstance = instance
		};
	}
}
