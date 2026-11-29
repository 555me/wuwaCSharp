using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ActivateResetPoint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ActivateResetPoint? FbInstance;

	public static ActivateResetPoint Create(Aki.TDConfigMgr.Action.Fb.ActivateResetPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActivateResetPoint
		{
			FbInstance = instance
		};
	}
}
