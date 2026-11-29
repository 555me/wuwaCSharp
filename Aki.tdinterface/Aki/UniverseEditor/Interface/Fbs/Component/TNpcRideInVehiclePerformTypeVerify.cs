using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TNpcRideInVehiclePerformTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TNpcRideInVehiclePerformType)typeId switch
		{
			TNpcRideInVehiclePerformType.ICyberpunkShareEmptyVehiclePerform => ICyberpunkShareEmptyVehiclePerformVerify.Verify(verifier, tablePos), 
			TNpcRideInVehiclePerformType.INpcRideInAutoGongduolaPerform => INpcRideInAutoGongduolaPerformVerify.Verify(verifier, tablePos), 
			TNpcRideInVehiclePerformType.INpcRideInGongduolaPerform => INpcRideInGongduolaPerformVerify.Verify(verifier, tablePos), 
			TNpcRideInVehiclePerformType.IWoodenOxenAndFlowingHorsesPerform => IWoodenOxenAndFlowingHorsesPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
