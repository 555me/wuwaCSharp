using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IVehicleCondition_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IVehicleCondition_Union)typeId switch
		{
			IVehicleCondition_Union.IVehicleCondition => IVehicleConditionVerify.Verify(verifier, tablePos), 
			IVehicleCondition_Union.ICheckIsUsingVehicle => ICheckIsUsingVehicleVerify.Verify(verifier, tablePos), 
			IVehicleCondition_Union.ICheckIsPlayerUsingVehicle => ICheckIsPlayerUsingVehicleVerify.Verify(verifier, tablePos), 
			IVehicleCondition_Union.ICheckVehicleSpeedCondition => ICheckVehicleSpeedConditionVerify.Verify(verifier, tablePos), 
			IVehicleCondition_Union.ICheckVehicleTriggerAngleCondition => ICheckVehicleTriggerAngleConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
