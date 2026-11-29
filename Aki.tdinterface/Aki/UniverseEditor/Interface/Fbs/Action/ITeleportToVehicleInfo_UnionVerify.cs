using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ITeleportToVehicleInfo_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ITeleportToVehicleInfo_Union)typeId switch
		{
			ITeleportToVehicleInfo_Union.ITeleportToVehicleInfo => ITeleportToVehicleInfoVerify.Verify(verifier, tablePos), 
			ITeleportToVehicleInfo_Union.ITeleportToAndEnterFishingBoat => ITeleportToAndEnterFishingBoatVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
