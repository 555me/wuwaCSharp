using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FinishState : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FinishState? FbInstance;

	public static FinishState Create(Aki.TDConfigMgr.Action.Fb.FinishState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FinishState
		{
			FbInstance = instance
		};
	}
}
