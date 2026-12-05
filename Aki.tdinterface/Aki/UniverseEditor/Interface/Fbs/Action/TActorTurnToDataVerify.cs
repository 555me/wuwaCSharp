using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TActorTurnToDataVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TActorTurnToData)typeId switch
		{
			TActorTurnToData.IActorTurnToEmptyData => IActorTurnToEmptyDataVerify.Verify(verifier, tablePos), 
			TActorTurnToData.IActorTurnToEntityData => IActorTurnToEntityDataVerify.Verify(verifier, tablePos), 
			TActorTurnToData.IActorTurnToPlayerData => IActorTurnToPlayerDataVerify.Verify(verifier, tablePos), 
			TActorTurnToData.IActorTurnToPositionData => IActorTurnToPositionDataVerify.Verify(verifier, tablePos), 
			TActorTurnToData.IActorTurnToTalkerData => IActorTurnToTalkerDataVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
