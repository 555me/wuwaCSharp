using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ClearFishingCabinInSaleItems : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ClearFishingCabinInSaleItems? FbInstance;

	public static ClearFishingCabinInSaleItems Create(Aki.TDConfigMgr.Action.Fb.ClearFishingCabinInSaleItems? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ClearFishingCabinInSaleItems
		{
			FbInstance = instance
		};
	}
}
