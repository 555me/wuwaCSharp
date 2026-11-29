using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class DangoAbyssActivatePortal : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.DangoAbyssActivatePortal? FbInstance;

	public static DangoAbyssActivatePortal Create(Aki.TDConfigMgr.Action.Fb.DangoAbyssActivatePortal? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DangoAbyssActivatePortal
		{
			FbInstance = instance
		};
	}
}
