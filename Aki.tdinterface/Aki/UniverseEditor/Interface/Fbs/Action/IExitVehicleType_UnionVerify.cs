using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IExitVehicleType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IExitVehicleType_Union)typeId switch
		{
			IExitVehicleType_Union.IExitVehicleType => IExitVehicleTypeVerify.Verify(verifier, tablePos), 
			IExitVehicleType_Union.IExitVehicleLaunch => IExitVehicleLaunchVerify.Verify(verifier, tablePos), 
			IExitVehicleType_Union.IExitVehicleStandUp => IExitVehicleStandUpVerify.Verify(verifier, tablePos), 
			IExitVehicleType_Union.IExitVehicleTeleport => IExitVehicleTeleportVerify.Verify(verifier, tablePos), 
			IExitVehicleType_Union.IExitVehicleSeatStandUp => IExitVehicleSeatStandUpVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
