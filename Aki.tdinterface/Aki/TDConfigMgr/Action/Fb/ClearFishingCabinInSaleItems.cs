using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClearFishingCabinInSaleItems : ActionParams
{
	private IClearFishingCabinInSaleItems Instance;

	public static ClearFishingCabinInSaleItems Create(IClearFishingCabinInSaleItems? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClearFishingCabinInSaleItems
		{
			Instance = instance.Value
		};
	}
}
