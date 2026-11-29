using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IOpenInfrastructureItemDeliveryWithReturnT
{
	public ESystemType Type { get; set; }

	public TInfrastructureItemDeliveryOptionUnion DeliveryType { get; set; }

	public TVarRefUnion ReturnVar { get; set; }

	public IOpenInfrastructureItemDeliveryWithReturnT()
	{
		Type = ESystemType.Shop;
		DeliveryType = null;
		ReturnVar = null;
	}
}
