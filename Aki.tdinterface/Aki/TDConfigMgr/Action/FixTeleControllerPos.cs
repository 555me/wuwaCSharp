using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class FixTeleControllerPos : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.FixTeleControllerPos? FbInstance;

	public static FixTeleControllerPos Create(Aki.TDConfigMgr.Action.Fb.FixTeleControllerPos? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FixTeleControllerPos
		{
			FbInstance = instance
		};
	}
}
