using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TInfrastructureItemDeliveryOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TInfrastructureItemDeliveryOption)typeId switch
		{
			TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryObservatory => IInfrastructureItemDeliveryObservatoryVerify.Verify(verifier, tablePos), 
			TInfrastructureItemDeliveryOption.IInfrastructureItemDeliveryRoadBuild => IInfrastructureItemDeliveryRoadBuildVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
