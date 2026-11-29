using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FinishDoInteract : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FinishDoInteract? FbInstance;

	public static FinishDoInteract Create(Aki.TDConfigMgr.Action.Fb.FinishDoInteract? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FinishDoInteract
		{
			FbInstance = instance
		};
	}
}
