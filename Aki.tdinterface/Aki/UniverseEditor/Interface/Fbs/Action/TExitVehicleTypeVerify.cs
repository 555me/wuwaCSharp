using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TExitVehicleTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TExitVehicleType)typeId switch
		{
			TExitVehicleType.IExitVehicleLaunch => IExitVehicleLaunchVerify.Verify(verifier, tablePos), 
			TExitVehicleType.IExitVehicleSeatStandUp => IExitVehicleSeatStandUpVerify.Verify(verifier, tablePos), 
			TExitVehicleType.IExitVehicleStandUp => IExitVehicleStandUpVerify.Verify(verifier, tablePos), 
			TExitVehicleType.IExitVehicleTeleport => IExitVehicleTeleportVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
