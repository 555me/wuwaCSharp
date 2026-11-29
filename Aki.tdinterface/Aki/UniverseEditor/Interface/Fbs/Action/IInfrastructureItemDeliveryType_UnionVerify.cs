using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IInfrastructureItemDeliveryType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IInfrastructureItemDeliveryType_Union)typeId switch
		{
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryType => IInfrastructureItemDeliveryTypeVerify.Verify(verifier, tablePos), 
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryObservatory => IInfrastructureItemDeliveryObservatoryVerify.Verify(verifier, tablePos), 
			IInfrastructureItemDeliveryType_Union.IInfrastructureItemDeliveryRoadBuild => IInfrastructureItemDeliveryRoadBuildVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
