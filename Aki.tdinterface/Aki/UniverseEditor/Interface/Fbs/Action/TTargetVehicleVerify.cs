using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TTargetVehicleVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TTargetVehicle)typeId switch
		{
			TTargetVehicle.IAppointedVehicle => IAppointedVehicleVerify.Verify(verifier, tablePos), 
			TTargetVehicle.ICurrentVehicle => ICurrentVehicleVerify.Verify(verifier, tablePos), 
			TTargetVehicle.IFishingBoatVehicle => IFishingBoatVehicleVerify.Verify(verifier, tablePos), 
			TTargetVehicle.ISelfVehicle => ISelfVehicleVerify.Verify(verifier, tablePos), 
			TTargetVehicle.ITriggeredVehicle => ITriggeredVehicleVerify.Verify(verifier, tablePos), 
			TTargetVehicle.IVehiclePlayerMotor => IVehiclePlayerMotorVerify.Verify(verifier, tablePos), 
			TTargetVehicle.IVehicleTeam => IVehicleTeamVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
