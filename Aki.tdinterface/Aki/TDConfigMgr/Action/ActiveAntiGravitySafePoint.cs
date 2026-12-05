using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ActiveAntiGravitySafePoint : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ActiveAntiGravitySafePoint? FbInstance;

	public static ActiveAntiGravitySafePoint Create(Aki.TDConfigMgr.Action.Fb.ActiveAntiGravitySafePoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ActiveAntiGravitySafePoint
		{
			FbInstance = instance
		};
	}
}
