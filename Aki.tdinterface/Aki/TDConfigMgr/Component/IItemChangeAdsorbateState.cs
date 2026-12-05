using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IItemChangeAdsorbateState
{
	protected Aki.TDConfigMgr.Component.Fb.IItemChangeAdsorbateState? FbInstance;

	public static IItemChangeAdsorbateState Create(Aki.TDConfigMgr.Component.Fb.IItemChangeAdsorbateState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IItemChangeAdsorbateState
		{
			FbInstance = instance
		};
	}
}
