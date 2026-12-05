namespace Aki.UniverseEditor.Interface.Fbs.Action;

public enum ITargetVehicle_Union : byte
{
	NONE,
	ITargetVehicle,
	ICurrentVehicle,
	ISelfVehicle,
	IAppointedVehicle,
	ITriggeredVehicle,
	IFishingBoatVehicle,
	IVehicleTeam,
	IVehiclePlayerMotor
}
