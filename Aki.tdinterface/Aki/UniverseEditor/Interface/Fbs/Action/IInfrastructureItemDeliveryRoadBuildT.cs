namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInfrastructureItemDeliveryRoadBuildT
{
	public EInfrastructureItemDeliveryType Type { get; set; }

	public int Id { get; set; }

	public IInfrastructureItemDeliveryRoadBuildT()
	{
		Type = EInfrastructureItemDeliveryType.Observatory;
		Id = 0;
	}
}
