using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFaceShadowRangeLock
{
	protected Aki.TDConfigMgr.Action.Fb.IFaceShadowRangeLock? FbInstance;

	public static IFaceShadowRangeLock Create(Aki.TDConfigMgr.Action.Fb.IFaceShadowRangeLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFaceShadowRangeLock
		{
			FbInstance = instance
		};
	}
}
