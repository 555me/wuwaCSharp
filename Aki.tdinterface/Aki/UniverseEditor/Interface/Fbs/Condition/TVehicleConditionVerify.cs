using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TVehicleConditionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TVehicleCondition)typeId switch
		{
			TVehicleCondition.ICheckIsPlayerUsingVehicle => ICheckIsPlayerUsingVehicleVerify.Verify(verifier, tablePos), 
			TVehicleCondition.ICheckIsUsingVehicle => ICheckIsUsingVehicleVerify.Verify(verifier, tablePos), 
			TVehicleCondition.ICheckVehicleSpeedCondition => ICheckVehicleSpeedConditionVerify.Verify(verifier, tablePos), 
			TVehicleCondition.ICheckVehicleTriggerAngleCondition => ICheckVehicleTriggerAngleConditionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
