using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class INpcRideInVehiclePerformType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INpcRideInVehiclePerformType_Union)typeId switch
		{
			INpcRideInVehiclePerformType_Union.INpcRideInVehiclePerformType => INpcRideInVehiclePerformTypeVerify.Verify(verifier, tablePos), 
			INpcRideInVehiclePerformType_Union.INpcRideInGongduolaPerform => INpcRideInGongduolaPerformVerify.Verify(verifier, tablePos), 
			INpcRideInVehiclePerformType_Union.INpcRideInAutoGongduolaPerform => INpcRideInAutoGongduolaPerformVerify.Verify(verifier, tablePos), 
			INpcRideInVehiclePerformType_Union.ICyberpunkShareEmptyVehiclePerform => ICyberpunkShareEmptyVehiclePerformVerify.Verify(verifier, tablePos), 
			INpcRideInVehiclePerformType_Union.IWoodenOxenAndFlowingHorsesPerform => IWoodenOxenAndFlowingHorsesPerformVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
