using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IActorTurnToData_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IActorTurnToData_Union)typeId switch
		{
			IActorTurnToData_Union.IActorTurnToData => IActorTurnToDataVerify.Verify(verifier, tablePos), 
			IActorTurnToData_Union.IActorTurnToTalkerData => IActorTurnToTalkerDataVerify.Verify(verifier, tablePos), 
			IActorTurnToData_Union.IActorTurnToEmptyData => IActorTurnToEmptyDataVerify.Verify(verifier, tablePos), 
			IActorTurnToData_Union.IActorTurnToEntityData => IActorTurnToEntityDataVerify.Verify(verifier, tablePos), 
			IActorTurnToData_Union.IActorTurnToPositionData => IActorTurnToPositionDataVerify.Verify(verifier, tablePos), 
			IActorTurnToData_Union.IActorTurnToPlayerData => IActorTurnToPlayerDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
