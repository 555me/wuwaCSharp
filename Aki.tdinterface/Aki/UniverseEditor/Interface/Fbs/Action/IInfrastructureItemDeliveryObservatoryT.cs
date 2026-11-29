namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrastructureItemDeliveryObservatoryT
{
	public EInfrastructureItemDeliveryType Type { get; set; }

	public int Id { get; set; }

	public IInfrastructureItemDeliveryObservatoryT()
	{
		Type = EInfrastructureItemDeliveryType.Observatory;
		Id = 0;
	}
}
