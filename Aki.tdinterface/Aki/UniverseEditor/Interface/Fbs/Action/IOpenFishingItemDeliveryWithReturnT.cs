using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenFishingItemDeliveryWithReturnT
{
	public ESystemType Type { get; set; }

	public int PresetId { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenFishingItemDeliveryWithReturnT()
	{
		Type = ESystemType.Shop;
		PresetId = 0;
		ReturnVar = null;
	}
}
