namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public enum TVehicleCondition : byte
{
	NONE,
	ICheckIsPlayerUsingVehicle,
	ICheckIsUsingVehicle,
	ICheckVehicleSpeedCondition,
	ICheckVehicleTriggerAngleCondition
}
