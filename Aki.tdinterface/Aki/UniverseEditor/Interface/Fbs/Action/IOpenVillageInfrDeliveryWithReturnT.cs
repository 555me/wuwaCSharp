using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenVillageInfrDeliveryWithReturnT
{
	public ESystemType Type { get; set; }

	public TVillageInfrBuildTypeUnion DeliveryType { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenVillageInfrDeliveryWithReturnT()
	{
		Type = ESystemType.Shop;
		DeliveryType = null;
		ReturnVar = null;
	}
}
