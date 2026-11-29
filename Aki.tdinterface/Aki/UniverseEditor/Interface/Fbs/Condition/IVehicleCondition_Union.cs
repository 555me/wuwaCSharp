namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public enum IVehicleCondition_Union : byte
{
	NONE,
	IVehicleCondition,
	ICheckIsUsingVehicle,
	ICheckIsPlayerUsingVehicle,
	ICheckVehicleSpeedCondition,
	ICheckVehicleTriggerAngleCondition
}
