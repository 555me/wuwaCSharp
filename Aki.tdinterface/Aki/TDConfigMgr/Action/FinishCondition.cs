using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FinishCondition : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FinishCondition? FbInstance;

	public static FinishCondition Create(Aki.TDConfigMgr.Action.Fb.FinishCondition? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FinishCondition
		{
			FbInstance = instance
		};
	}
}
