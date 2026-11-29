using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITargetVehicle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITargetVehicle_Union)typeId switch
		{
			ITargetVehicle_Union.ITargetVehicle => ITargetVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.ICurrentVehicle => ICurrentVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.ISelfVehicle => ISelfVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.IAppointedVehicle => IAppointedVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.ITriggeredVehicle => ITriggeredVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.IFishingBoatVehicle => IFishingBoatVehicleVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.IVehicleTeam => IVehicleTeamVerify.Verify(verifier, tablePos), 
			ITargetVehicle_Union.IVehiclePlayerMotor => IVehiclePlayerMotorVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
