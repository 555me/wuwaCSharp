using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public static class IRecallVehicle_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IRecallVehicle_Union)typeId switch
		{
			IRecallVehicle_Union.IRecallVehicle => IRecallVehicleVerify.Verify(verifier, tablePos), 
			IRecallVehicle_Union.IRecallFishingBoat => IRecallFishingBoatVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
